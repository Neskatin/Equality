using SecureHive.Equality;

namespace SecureHive.Equality.Generator.Test.TestTypes.InheritanceEquality;

[Equatable]
public partial record BaseRecord(int Value);

public sealed record DerivedRecord(int Value, string Name) : BaseRecord(Value);

public class BaseClassWithValue
{
    public int Value { get; init; }
}

[Equatable]
public partial class ClassHidingBaseValue : BaseClassWithValue
{
    public ClassHidingBaseValue(int baseValue)
    {
        base.Value = baseValue;
    }

    public new int Value { get; init; }
}
