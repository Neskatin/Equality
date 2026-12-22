namespace SecureHive.Equality;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public sealed class EquatableAttribute : Attribute
{
    public bool Explicit { get; set; }

    public bool IgnoreInheritedMembers { get; set; }
}
