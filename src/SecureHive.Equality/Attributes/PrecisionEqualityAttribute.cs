namespace SecureHive.Equality;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
public sealed class PrecisionEqualityAttribute(double precision) : Attribute
{
    public double Precision { get; } = precision;
}
