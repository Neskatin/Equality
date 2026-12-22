using SecureHive.Equality;

namespace SecureHive.Equality.Generator.Test.TestTypes.DefaultPropertyEquality;

public enum TestStatus
{
    Draft,
    Published,
}

[Equatable]
public partial class ClassWithIntProperty
{
    public int Value { get; init; }
}

[Equatable]
public partial class ClassWithStringProperty
{
    public string? Value { get; init; }
}

[Equatable]
public partial class ClassWithBoolProperty
{
    public bool Value { get; init; }
}

[Equatable]
public partial class ClassWithDecimalProperty
{
    public decimal Value { get; init; }
}

[Equatable]
public partial class ClassWithDateTimeProperty
{
    public DateTime Value { get; init; }
}

[Equatable]
public partial class ClassWithGuidProperty
{
    public Guid Value { get; init; }
}

[Equatable]
public partial class ClassWithNullableIntProperty
{
    public int? Value { get; init; }
}

[Equatable]
public partial class ClassWithEnumProperty
{
    public TestStatus Value { get; init; }
}

[Equatable]
public partial record RecordWithIntProperty(int Value);

[Equatable]
public partial record RecordWithStringProperty(string? Value);

[Equatable]
public partial record RecordWithBoolProperty(bool Value);

[Equatable]
public partial record RecordWithDecimalProperty(decimal Value);

[Equatable]
public partial record RecordWithDateTimeProperty(DateTime Value);

[Equatable]
public partial record RecordWithGuidProperty(Guid Value);

[Equatable]
public partial record RecordWithNullableIntProperty(int? Value);

[Equatable]
public partial record RecordWithEnumProperty(TestStatus Value);
