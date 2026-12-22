namespace SecureHive.Equality;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
public sealed class SetEqualityAttribute : OrderedEqualityAttribute
{
    public SetEqualityAttribute()
    {
    }

    public SetEqualityAttribute(StringComparison stringComparison)
        : base(stringComparison)
    {
    }

    public SetEqualityAttribute(Type comparerType, string comparerMemberName = "Default")
        : base(comparerType, comparerMemberName)
    {
    }
}
