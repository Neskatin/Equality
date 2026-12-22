using SecureHive.Equality;

namespace SecureHive.Equality.Generator.Test.TestTypes.AttributeEquality;

public sealed record ReferenceValue(string Text)
{
    public string Text { get; set; } = Text;
}

public sealed class CaseInsensitiveStringComparer : IEqualityComparer<string?>
{
    public static CaseInsensitiveStringComparer Default { get; } = new();

    public bool Equals(string? x, string? y) => string.Equals(x, y, StringComparison.OrdinalIgnoreCase);

    public int GetHashCode(string? obj) => StringComparer.OrdinalIgnoreCase.GetHashCode(obj ?? string.Empty);
}

[Equatable(Explicit = true)]
public partial class ClassWithDefaultEqualityAttribute
{
    [DefaultEquality]
    public int Value { get; init; }
}

[Equatable]
public partial class ClassWithIgnoreEqualityAttribute
{
    [IgnoreEquality]
    public int Value { get; init; }
}

[Equatable]
public partial class ClassWithStringEqualityAttribute
{
    [StringEquality(StringComparison.OrdinalIgnoreCase)]
    public string? Value { get; init; }
}

[Equatable]
public partial class ClassWithPrecisionEqualityAttribute
{
    [PrecisionEquality(0.1)]
    public double Value { get; init; }
}

[Equatable]
public partial class ClassWithReferenceEqualityAttribute
{
    [ReferenceEquality]
    public ReferenceValue? Value { get; init; }
}

[Equatable]
public partial class ClassWithCustomEqualityAttribute
{
    [CustomEquality(typeof(CaseInsensitiveStringComparer))]
    public string? Value { get; init; }
}

[Equatable]
public partial class ClassWithOrderedEqualityAttribute
{
    [OrderedEquality(StringComparison.OrdinalIgnoreCase)]
    public string[]? Value { get; init; }
}

[Equatable]
public partial class ClassWithUnorderedEqualityAttribute
{
    [UnorderedEquality(StringComparison.OrdinalIgnoreCase)]
    public string[]? Value { get; init; }
}

[Equatable]
public partial class ClassWithSetEqualityAttribute
{
    [SetEquality(StringComparison.OrdinalIgnoreCase)]
    public string[]? Value { get; init; }
}

[Equatable(Explicit = true)]
public partial record RecordWithDefaultEqualityAttribute([property: DefaultEquality] int Value);

[Equatable]
public partial record RecordWithIgnoreEqualityAttribute([property: IgnoreEquality] int Value);

[Equatable]
public partial record RecordWithStringEqualityAttribute([property: StringEquality(StringComparison.OrdinalIgnoreCase)] string? Value);

[Equatable]
public partial record RecordWithPrecisionEqualityAttribute([property: PrecisionEquality(0.1)] double Value);

[Equatable]
public partial record RecordWithReferenceEqualityAttribute([property: ReferenceEquality] ReferenceValue? Value);

[Equatable]
public partial record RecordWithCustomEqualityAttribute([property: CustomEquality(typeof(CaseInsensitiveStringComparer))] string? Value);

[Equatable]
public partial record RecordWithOrderedEqualityAttribute([property: OrderedEquality(StringComparison.OrdinalIgnoreCase)] string[]? Value);

[Equatable]
public partial record RecordWithUnorderedEqualityAttribute([property: UnorderedEquality(StringComparison.OrdinalIgnoreCase)] string[]? Value);

[Equatable]
public partial record RecordWithSetEqualityAttribute([property: SetEquality(StringComparison.OrdinalIgnoreCase)] string[]? Value);
