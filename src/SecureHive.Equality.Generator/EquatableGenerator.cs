using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace SecureHive.Equality.Generator;

[Generator(LanguageNames.CSharp)]
public sealed class EquatableGenerator : IIncrementalGenerator
{
    private const string EquatableAttributeName = "SecureHive.Equality.EquatableAttribute";

    private static readonly SymbolDisplayFormat NullableFullyQualifiedFormat = SymbolDisplayFormat.FullyQualifiedFormat
        .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(static output => output.AddSource(
            "SecureHive.Equality.GeneratorRuntime.g.cs",
            SourceText.From(GeneratorRuntime.Source, Encoding.UTF8)));

        var types = context.SyntaxProvider.ForAttributeWithMetadataName(
                EquatableAttributeName,
                static (node, _) => node is TypeDeclarationSyntax,
                static (syntaxContext, _) => BuildTypeModel((INamedTypeSymbol)syntaxContext.TargetSymbol))
            .Where(static model => model is not null);

        context.RegisterSourceOutput(types, static (productionContext, model) =>
        {
            if (model is null)
            {
                return;
            }

            productionContext.AddSource($"{model.HintName}.Equality.g.cs", SourceText.From(Generate(model), Encoding.UTF8));
        });
    }

    private static TypeModel? BuildTypeModel(INamedTypeSymbol type)
    {
        if (type.TypeKind is not TypeKind.Class and not TypeKind.Struct)
        {
            return null;
        }

        if (!type.DeclaringSyntaxReferences.Any(reference =>
                reference.GetSyntax() is TypeDeclarationSyntax declaration &&
                declaration.Modifiers.Any(SyntaxKind.PartialKeyword)))
        {
            return null;
        }

        var equatable = type.GetAttributes().First(attribute => IsAttribute(attribute, "SecureHive.Equality.EquatableAttribute"));
        var explicitMode = GetNamedBool(equatable, "Explicit");
        var ignoreInheritedMembers = GetNamedBool(equatable, "IgnoreInheritedMembers");

        return new(
            Namespace: type.ContainingNamespace.IsGlobalNamespace ? null : type.ContainingNamespace.ToDisplayString(),
            Name: type.Name,
            TypeParameters: [.. type.TypeParameters.Select(parameter => parameter.Name)],
            TypeArguments: [.. type.TypeArguments.Select(ToGlobalName)],
            Constraints: [.. type.TypeParameters.Select(BuildConstraint).Where(static constraint => constraint.Length > 0)],
            IsValueType: type.TypeKind == TypeKind.Struct,
            IsRecord: type.IsRecord,
            IsSealed: type.IsSealed,
            Members: GetMembers(type, explicitMode, ignoreInheritedMembers),
            HintName: type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)
                .Replace("global::", string.Empty)
                .Replace('.', '_')
                .Replace('<', '_')
                .Replace('>', '_')
                .Replace(',', '_'));
    }

    private static ImmutableArray<MemberModel> GetMembers(INamedTypeSymbol type, bool explicitMode, bool ignoreInheritedMembers)
    {
        var members = ImmutableArray.CreateBuilder<MemberModel>();
        var derivedMemberNames = new HashSet<string>(StringComparer.Ordinal);

        for (var current = type; current is not null && current.SpecialType != SpecialType.System_Object; current = ignoreInheritedMembers ? null : current.BaseType)
        {
            var currentMembers = current.GetMembers();
            foreach (var symbol in currentMembers)
            {
                if (symbol.IsStatic || symbol.DeclaredAccessibility != Accessibility.Public)
                {
                    continue;
                }

                var hiddenDeclaringType = derivedMemberNames.Contains(symbol.Name)
                    ? current.ToDisplayString(NullableFullyQualifiedFormat)
                    : null;

                if (symbol is IPropertySymbol property)
                {
                    if (property.IsIndexer || property.GetMethod is null)
                    {
                        continue;
                    }

                    AddMember(members, property, property.Type, property.Name, hiddenDeclaringType, isField: false, explicitMode);
                }
                else if (symbol is IFieldSymbol field)
                {
                    AddMember(members, field, field.Type, field.Name, hiddenDeclaringType, isField: true, explicitMode: true);
                }
            }

            if (ignoreInheritedMembers)
            {
                break;
            }

            derivedMemberNames.UnionWith(currentMembers.Select(static member => member.Name));
        }

        return members.ToImmutable();
    }

    private static void AddMember(
        ImmutableArray<MemberModel>.Builder members,
        ISymbol symbol,
        ITypeSymbol type,
        string name,
        string? hiddenDeclaringType,
        bool isField,
        bool explicitMode)
    {
        var attributes = symbol.GetAttributes();
        if (attributes.Any(static attribute => IsAttribute(attribute, "SecureHive.Equality.IgnoreEqualityAttribute")))
        {
            return;
        }

        var comparer = GetComparer(attributes);
        if (explicitMode && comparer.Kind == EqualityKind.Default && !attributes.Any(static attribute => IsEqualityAttribute(attribute)))
        {
            return;
        }

        members.Add(new(name, ToGlobalName(type), hiddenDeclaringType, isField, comparer));
    }

    private static ComparerModel GetComparer(ImmutableArray<AttributeData> attributes)
    {
        foreach (var attribute in attributes)
        {
            if (IsAttribute(attribute, "SecureHive.Equality.ReferenceEqualityAttribute"))
            {
                return new(EqualityKind.Reference, null, null, null);
            }

            if (IsAttribute(attribute, "SecureHive.Equality.StringEqualityAttribute"))
            {
                return new(EqualityKind.String, null, null, FormatStringComparison(attribute.ConstructorArguments[0].Value));
            }

            if (IsAttribute(attribute, "SecureHive.Equality.PrecisionEqualityAttribute"))
            {
                return new(EqualityKind.Precision, null, null, Convert.ToString(attribute.ConstructorArguments[0].Value, CultureInfo.InvariantCulture));
            }

            if (IsAttribute(attribute, "SecureHive.Equality.CustomEqualityAttribute"))
            {
                var comparerType = (ITypeSymbol?)attribute.ConstructorArguments[0].Value;
                var memberName = attribute.ConstructorArguments.Length > 1
                    ? (string?)attribute.ConstructorArguments[1].Value
                    : "Default";
                return new(EqualityKind.Custom, comparerType is null ? null : ToGlobalName(comparerType), memberName ?? "Default", null);
            }

            if (IsAttribute(attribute, "SecureHive.Equality.OrderedEqualityAttribute"))
            {
                return BuildSequenceComparer(attribute, EqualityKind.Ordered);
            }

            if (IsAttribute(attribute, "SecureHive.Equality.UnorderedEqualityAttribute"))
            {
                return BuildSequenceComparer(attribute, EqualityKind.Unordered);
            }

            if (IsAttribute(attribute, "SecureHive.Equality.SetEqualityAttribute"))
            {
                return BuildSequenceComparer(attribute, EqualityKind.Set);
            }
        }

        return new(EqualityKind.Default, null, null, null);
    }

    private static ComparerModel BuildSequenceComparer(AttributeData attribute, EqualityKind kind)
    {
        if (attribute.ConstructorArguments is { Length: 1 } &&
            attribute.ConstructorArguments[0].Value is int or StringComparison)
        {
            return new(kind, null, null, FormatStringComparison(attribute.ConstructorArguments[0].Value));
        }

        if (attribute.ConstructorArguments.Length > 0 && attribute.ConstructorArguments[0].Value is ITypeSymbol comparerType)
        {
            var memberName = attribute.ConstructorArguments.Length > 1
                ? (string?)attribute.ConstructorArguments[1].Value
                : "Default";
            return new(kind, ToGlobalName(comparerType), memberName ?? "Default", null);
        }

        return new(kind, null, null, null);
    }

    private static string Generate(TypeModel type)
    {
        var source = new StringBuilder();
        source.AppendLine("// <auto-generated/>");
        source.AppendLine("#nullable enable");

        if (type.Namespace is not null)
        {
            source.Append("namespace ").Append(type.Namespace).AppendLine();
            source.AppendLine("{");
        }

        source.Append("partial ");
        if (type.IsRecord)
        {
            source.Append(type.IsValueType ? "record struct " : "record class ");
        }
        else
        {
            source.Append(type.IsValueType ? "struct " : "class ");
        }

        source.Append(type.Name);
        if (type.TypeParameters.Length > 0)
        {
            source.Append('<').Append(string.Join(", ", type.TypeParameters)).Append('>');
        }

        if (!type.IsRecord)
        {
            source.Append(" : global::System.IEquatable<").Append(type.SelfType).AppendLine(">");
        }
        else
        {
            source.AppendLine();
        }
        foreach (var constraint in type.Constraints)
        {
            source.AppendLine(constraint);
        }

        source.AppendLine("{");
        GenerateBody(source, type);
        source.AppendLine("}");

        if (type.Namespace is not null)
        {
            source.AppendLine("}");
        }

        return source.ToString();
    }

    private static void GenerateBody(StringBuilder source, TypeModel type)
    {
        var self = type.SelfType;
        var nullableSelf = type.IsValueType ? self : self + "?";

        source.Append("    public ");
        if (type is { IsRecord: true, IsValueType: false, IsSealed: false })
        {
            source.Append("virtual ");
        }

        source.Append("bool Equals(").Append(nullableSelf).AppendLine(" other) => EqualityComparer.Default.Equals(this, other);");
        source.AppendLine();
        if (!type.IsRecord)
        {
            source.AppendLine("    public override bool Equals(object? obj)");
            source.AppendLine("    {");
            source.Append("        return obj is ").Append(self).AppendLine(" other && Equals(other);");
            source.AppendLine("    }");
            source.AppendLine();
        }

        source.AppendLine("    public override int GetHashCode() => EqualityComparer.Default.GetHashCode(this);");
        source.AppendLine();
        if (!type.IsRecord)
        {
            source.Append("    public static bool operator ==(").Append(nullableSelf).Append(" left, ").Append(nullableSelf).AppendLine(" right) => EqualityComparer.Default.Equals(left, right);");
            source.Append("    public static bool operator !=(").Append(nullableSelf).Append(" left, ").Append(nullableSelf).AppendLine(" right) => !EqualityComparer.Default.Equals(left, right);");
            source.AppendLine();
        }

        source.AppendLine("    public sealed class EqualityComparer : global::System.Collections.Generic.IEqualityComparer<" + self + ">");
        source.AppendLine("    {");
        source.AppendLine("        public static EqualityComparer Default { get; } = new EqualityComparer();");
        source.AppendLine();
        source.Append("        public bool Equals(").Append(nullableSelf).Append(" x, ").Append(nullableSelf).AppendLine(" y)");
        source.AppendLine("        {");
        if (!type.IsValueType)
        {
            source.AppendLine("            if (global::System.Object.ReferenceEquals(x, y))");
            source.AppendLine("            {");
            source.AppendLine("                return true;");
            source.AppendLine("            }");
            source.AppendLine();
            source.AppendLine("            if (x is null || y is null)");
            source.AppendLine("            {");
            source.AppendLine("                return false;");
            source.AppendLine("            }");
            source.AppendLine();
        }

        if (type is { IsRecord: true, IsValueType: false })
        {
            source.AppendLine("            if (x.EqualityContract != y.EqualityContract)");
            source.AppendLine("            {");
            source.AppendLine("                return false;");
            source.AppendLine("            }");
            source.AppendLine();
        }

        if (type.Members.Length == 0)
        {
            source.AppendLine("            return true;");
        }
        else
        {
            source.AppendLine("            return");
            for (var index = 0; index < type.Members.Length; index++)
            {
                var suffix = index == type.Members.Length - 1 ? ";" : " &&";
                source.Append("                ").Append(EqualsExpression(type.Members[index])).AppendLine(suffix);
            }
        }

        source.AppendLine("        }");
        source.AppendLine();
        source.Append("        public int GetHashCode(").Append(self).AppendLine(" obj)");
        source.AppendLine("        {");
        source.AppendLine("            var hash = new global::System.HashCode();");
        foreach (var member in type.Members)
        {
            AppendHash(source, member);
        }

        source.AppendLine("            return hash.ToHashCode();");
        source.AppendLine("        }");
        source.AppendLine();
        source.Append("        public global::System.Collections.Generic.IEnumerable<global::SecureHive.Equality.Inequality> Inequalities(")
            .Append(nullableSelf).Append(" x, ").Append(nullableSelf)
            .AppendLine(" y, global::SecureHive.Equality.MemberPath? basePath = null)");
        source.AppendLine("        {");
        source.AppendLine("            basePath ??= global::SecureHive.Equality.MemberPath.Empty;");
        if (!type.IsValueType)
        {
            source.AppendLine("            if (x is null || y is null)");
            source.AppendLine("            {");
            source.AppendLine("                if (!global::System.Object.ReferenceEquals(x, y))");
            source.AppendLine("                {");
            source.AppendLine("                    yield return new global::SecureHive.Equality.Inequality(basePath, x, y);");
            source.AppendLine("                }");
            source.AppendLine();
            source.AppendLine("                yield break;");
            source.AppendLine("            }");
            source.AppendLine();
        }

        if (type is { IsRecord: true, IsValueType: false })
        {
            source.AppendLine("            if (x.EqualityContract != y.EqualityContract)");
            source.AppendLine("            {");
            source.AppendLine("                yield return new global::SecureHive.Equality.Inequality(basePath.Append(global::SecureHive.Equality.MemberPathSegment.Property(\"EqualityContract\")), x.EqualityContract, y.EqualityContract);");
            source.AppendLine("            }");
            source.AppendLine();
        }

        foreach (var member in type.Members)
        {
            source.Append("            if (!").Append(EqualsExpression(member)).AppendLine(")");
            source.AppendLine("            {");
            source.Append("                yield return new global::SecureHive.Equality.Inequality(basePath.Append(global::SecureHive.Equality.MemberPathSegment.")
                .Append(member.IsField ? "Field" : "Property")
                .Append("(\"")
                .Append(member.Name)
                .Append("\")), ")
                .Append(member.Access("x"))
                .Append(", ")
                .Append(member.Access("y"))
                .AppendLine(");");
            source.AppendLine("            }");
        }

        source.AppendLine("        }");
        source.AppendLine("    }");
    }

    private static string EqualsExpression(MemberModel member)
    {
        var left = member.Access("x");
        var right = member.Access("y");
        return member.Comparer.Kind switch
        {
            EqualityKind.Reference => $"global::System.Object.ReferenceEquals({left}, {right})",
            EqualityKind.String => $"string.Equals({left}, {right}, {member.Comparer.Value})",
            EqualityKind.Precision => $"(global::System.Math.Abs({left} - {right}) < {member.Comparer.Value})",
            EqualityKind.Custom => $"{member.Comparer.ComparerType}.{member.Comparer.MemberName}.Equals({left}, {right})",
            EqualityKind.Ordered => SequenceEqualsExpression(member, left, right, "SequenceEqual"),
            EqualityKind.Unordered => SequenceEqualsExpression(member, left, right, "UnorderedSequenceEqual"),
            EqualityKind.Set => SequenceEqualsExpression(member, left, right, "SetEqual"),
            _ => $"global::System.Collections.Generic.EqualityComparer<{member.TypeName}>.Default.Equals({left}, {right})",
        };
    }

    private static string SequenceEqualsExpression(MemberModel member, string left, string right, string methodName)
    {
        var comparer = SequenceComparerExpression(member);

        return comparer is null
            ? $"global::SecureHive.Equality.GeneratorRuntime.{methodName}({left}, {right})"
            : $"global::SecureHive.Equality.GeneratorRuntime.{methodName}({left}, {right}, {comparer})";
    }

    private static void AppendHash(StringBuilder source, MemberModel member)
    {
        if (member.Comparer.Kind == EqualityKind.Precision)
        {
            return;
        }

        if (member.Comparer.Kind == EqualityKind.Reference)
        {
            source.Append("            hash.Add(global::System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(")
                .Append(member.Access("obj")).AppendLine("));");
            return;
        }

        if (member.Comparer.Kind is EqualityKind.Ordered or EqualityKind.Unordered or EqualityKind.Set)
        {
            var methodName = member.Comparer.Kind switch
            {
                EqualityKind.Unordered => "GetUnorderedSequenceHashCode",
                EqualityKind.Set => "GetSetHashCode",
                _ => "GetSequenceHashCode",
            };
            var comparer = SequenceComparerExpression(member);
            source.Append("            hash.Add(global::SecureHive.Equality.GeneratorRuntime.")
                .Append(methodName)
                .Append('(')
                .Append(member.Access("obj"));
            if (comparer is not null)
            {
                source.Append(", ").Append(comparer);
            }

            source.AppendLine("));");
            return;
        }

        if (member.Comparer is { Kind: EqualityKind.String, Value: not null })
        {
            source.Append("            hash.Add(").Append(member.Access("obj")).Append(", global::System.StringComparer.")
                .Append(StringComparerName(member.Comparer.Value)).AppendLine(");");
            return;
        }

        if (member.Comparer.Kind == EqualityKind.Custom)
        {
            source.Append("            hash.Add(").Append(member.Access("obj")).Append(", ").Append(member.Comparer.ComparerType)
                .Append('.').Append(member.Comparer.MemberName).AppendLine(");");
            return;
        }

        source.Append("            hash.Add(").Append(member.Access("obj")).AppendLine(");");
    }

    private static string? SequenceComparerExpression(MemberModel member)
        => member.Comparer.StringComparerExpression is not null
            ? $"global::System.StringComparer.{StringComparerName(member.Comparer.StringComparerExpression)}"
            : member.Comparer.ComparerType is not null
                ? $"{member.Comparer.ComparerType}.{member.Comparer.MemberName}"
                : null;

    private static string BuildConstraint(ITypeParameterSymbol parameter)
    {
        var constraints = new List<string>();
        if (parameter.HasNotNullConstraint)
        {
            constraints.Add("notnull");
        }
        else if (parameter.HasReferenceTypeConstraint)
        {
            constraints.Add("class");
        }
        else if (parameter.HasValueTypeConstraint)
        {
            constraints.Add("struct");
        }

        constraints.AddRange(parameter.ConstraintTypes.Select(ToGlobalName));
        if (parameter.HasConstructorConstraint)
        {
            constraints.Add("new()");
        }

        return constraints.Count == 0
            ? string.Empty
            : $"    where {parameter.Name} : {string.Join(", ", constraints)}";
    }

    private static string ToGlobalName(ITypeSymbol type) => type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    private static bool GetNamedBool(AttributeData attribute, string name)
        => attribute.NamedArguments.FirstOrDefault(argument => argument.Key == name).Value.Value as bool? ?? false;

    private static bool IsEqualityAttribute(AttributeData attribute)
        => attribute.AttributeClass?.ContainingNamespace.ToDisplayString() == "SecureHive.Equality" &&
           attribute.AttributeClass.Name.EndsWith("EqualityAttribute", StringComparison.Ordinal);

    private static bool IsAttribute(AttributeData attribute, string metadataName)
        => attribute.AttributeClass?.ToDisplayString() == metadataName;

    private static string FormatStringComparison(object? value)
    {
        var comparison = value is StringComparison stringComparison
            ? stringComparison
            : (StringComparison)Convert.ToInt32(value, CultureInfo.InvariantCulture);

        return "global::System.StringComparison." + comparison;
    }

    private static string StringComparerName(string stringComparison)
        => stringComparison.Replace("global::System.StringComparison.", string.Empty) switch
        {
            "OrdinalIgnoreCase" => "OrdinalIgnoreCase",
            "Ordinal" => "Ordinal",
            "InvariantCulture" => "InvariantCulture",
            "InvariantCultureIgnoreCase" => "InvariantCultureIgnoreCase",
            "CurrentCulture" => "CurrentCulture",
            "CurrentCultureIgnoreCase" => "CurrentCultureIgnoreCase",
            _ => "Ordinal",
        };
}
