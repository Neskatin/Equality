namespace SecureHive.Equality.Generator;

internal sealed record MemberModel(string Name, string TypeName, bool IsField, ComparerModel Comparer);
