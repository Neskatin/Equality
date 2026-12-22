using System.Collections.Immutable;

namespace SecureHive.Equality.Generator;

internal sealed record TypeModel(
    string? Namespace,
    string Name,
    ImmutableArray<string> TypeParameters,
    ImmutableArray<string> TypeArguments,
    ImmutableArray<string> Constraints,
    bool IsValueType,
    bool IsRecord,
    bool IsSealed,
    ImmutableArray<MemberModel> Members,
    string HintName)
{
    public string SelfType => TypeArguments.Length == 0 ? Name : $"{Name}<{string.Join(", ", TypeArguments)}>";
}
