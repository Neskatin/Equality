namespace SecureHive.Equality;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
public sealed class CustomEqualityAttribute(Type equalityType, string fieldOrPropertyName = "Default") : Attribute
{
    public Type EqualityType { get; } = equalityType;

    public string FieldOrPropertyName { get; } = fieldOrPropertyName;
}
