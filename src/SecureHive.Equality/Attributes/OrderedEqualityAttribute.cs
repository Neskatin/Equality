namespace SecureHive.Equality;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
public class OrderedEqualityAttribute : Attribute
{
    public Type? ComparerType { get; }

    public string ComparerMemberName { get; }

    public StringComparison? StringComparison { get; }

    public OrderedEqualityAttribute() => ComparerMemberName = "Default";

    public OrderedEqualityAttribute(StringComparison stringComparison)
    {
        StringComparison = stringComparison;
        ComparerMemberName = "Default";
    }

    public OrderedEqualityAttribute(Type comparerType, string comparerMemberName = "Default")
    {
        ComparerType = comparerType;
        ComparerMemberName = comparerMemberName;
    }
}
