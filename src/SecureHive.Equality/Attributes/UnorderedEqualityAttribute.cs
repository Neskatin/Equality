namespace SecureHive.Equality;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
public sealed class UnorderedEqualityAttribute : OrderedEqualityAttribute
{
    public UnorderedEqualityAttribute()
    {
    }

    public UnorderedEqualityAttribute(StringComparison stringComparison)
        : base(stringComparison)
    {
    }

    public UnorderedEqualityAttribute(Type comparerType, string comparerMemberName = "Default")
        : base(comparerType, comparerMemberName)
    {
    }
}
