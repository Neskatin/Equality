using SecureHive.Equality.Generator.Test.TestTypes.DefaultPropertyEquality;

namespace SecureHive.Equality.Generator.Test;

public sealed class DefaultPropertyEqualityTests
{
    [Fact]
    public void ClassWithIntProperty_EqualsWhenValuesMatch()
    {
        // Arrange
        var left = new ClassWithIntProperty { Value = 42 };
        var right = new ClassWithIntProperty { Value = 42 };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ClassWithStringProperty_DoesNotEqualWhenValuesDiffer()
    {
        // Arrange
        var left = new ClassWithStringProperty { Value = "left" };
        var right = new ClassWithStringProperty { Value = "right" };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void ClassWithBoolProperty_EqualsWhenValuesMatch()
    {
        // Arrange
        var left = new ClassWithBoolProperty { Value = true };
        var right = new ClassWithBoolProperty { Value = true };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ClassWithDecimalProperty_DoesNotEqualWhenValuesDiffer()
    {
        // Arrange
        var left = new ClassWithDecimalProperty { Value = 10.50m };
        var right = new ClassWithDecimalProperty { Value = 10.51m };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void ClassWithDateTimeProperty_EqualsWhenValuesMatch()
    {
        // Arrange
        var value = new DateTime(2026, 6, 16, 8, 30, 0, DateTimeKind.Utc);
        var left = new ClassWithDateTimeProperty { Value = value };
        var right = new ClassWithDateTimeProperty { Value = value };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ClassWithGuidProperty_DoesNotEqualWhenValuesDiffer()
    {
        // Arrange
        var left = new ClassWithGuidProperty { Value = Guid.Parse("00000000-0000-0000-0000-000000000001") };
        var right = new ClassWithGuidProperty { Value = Guid.Parse("00000000-0000-0000-0000-000000000002") };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void ClassWithNullableIntProperty_EqualsWhenBothValuesAreNull()
    {
        // Arrange
        var left = new ClassWithNullableIntProperty { Value = null };
        var right = new ClassWithNullableIntProperty { Value = null };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ClassWithEnumProperty_DoesNotEqualWhenValuesDiffer()
    {
        // Arrange
        var left = new ClassWithEnumProperty { Value = TestStatus.Draft };
        var right = new ClassWithEnumProperty { Value = TestStatus.Published };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void RecordWithIntProperty_EqualsWhenValuesMatch()
    {
        // Arrange
        var left = new RecordWithIntProperty(42);
        var right = new RecordWithIntProperty(42);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void RecordWithStringProperty_DoesNotEqualWhenValuesDiffer()
    {
        // Arrange
        var left = new RecordWithStringProperty("left");
        var right = new RecordWithStringProperty("right");

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void RecordWithBoolProperty_EqualsWhenValuesMatch()
    {
        // Arrange
        var left = new RecordWithBoolProperty(true);
        var right = new RecordWithBoolProperty(true);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void RecordWithDecimalProperty_DoesNotEqualWhenValuesDiffer()
    {
        // Arrange
        var left = new RecordWithDecimalProperty(10.50m);
        var right = new RecordWithDecimalProperty(10.51m);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void RecordWithDateTimeProperty_EqualsWhenValuesMatch()
    {
        // Arrange
        var value = new DateTime(2026, 6, 16, 8, 30, 0, DateTimeKind.Utc);
        var left = new RecordWithDateTimeProperty(value);
        var right = new RecordWithDateTimeProperty(value);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void RecordWithGuidProperty_DoesNotEqualWhenValuesDiffer()
    {
        // Arrange
        var left = new RecordWithGuidProperty(Guid.Parse("00000000-0000-0000-0000-000000000001"));
        var right = new RecordWithGuidProperty(Guid.Parse("00000000-0000-0000-0000-000000000002"));

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void RecordWithNullableIntProperty_EqualsWhenBothValuesAreNull()
    {
        // Arrange
        var left = new RecordWithNullableIntProperty(null);
        var right = new RecordWithNullableIntProperty(null);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void RecordWithEnumProperty_DoesNotEqualWhenValuesDiffer()
    {
        // Arrange
        var left = new RecordWithEnumProperty(TestStatus.Draft);
        var right = new RecordWithEnumProperty(TestStatus.Published);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }
}
