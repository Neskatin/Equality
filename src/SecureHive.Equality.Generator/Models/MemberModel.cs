namespace SecureHive.Equality.Generator;

internal sealed record MemberModel(string Name, string TypeName, string? HiddenDeclaringType, bool IsField, ComparerModel Comparer)
{
    // Members hidden by a more derived type are only reachable through their declaring type.
    public string Access(string instance)
        => HiddenDeclaringType is null ? $"{instance}.{Name}" : $"(({HiddenDeclaringType}){instance}).{Name}";
}
