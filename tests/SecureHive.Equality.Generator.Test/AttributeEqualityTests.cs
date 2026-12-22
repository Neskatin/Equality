using SecureHive.Equality.Generator.Test.TestTypes.AttributeEquality;

namespace SecureHive.Equality.Generator.Test;

public sealed class AttributeEqualityTests
{
    [Fact]
    public void ClassWithDefaultEqualityAttribute_InExplicitModeComparesTheMarkedProperty()
    {
        // Arrange
        var left = new ClassWithDefaultEqualityAttribute { Value = 5 };
        var right = new ClassWithDefaultEqualityAttribute { Value = 5 };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ClassWithIgnoreEqualityAttribute_DoesNotCompareTheMarkedProperty()
    {
        // Arrange
        var left = new ClassWithIgnoreEqualityAttribute { Value = 5 };
        var right = new ClassWithIgnoreEqualityAttribute { Value = 9 };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
    }

    [Fact]
    public void ClassWithStringEqualityAttribute_UsesTheRequestedStringComparison()
    {
        // Arrange
        var left = new ClassWithStringEqualityAttribute { Value = "SecureHive" };
        var right = new ClassWithStringEqualityAttribute { Value = "securehive" };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ClassWithPrecisionEqualityAttribute_TreatsCloseNumbersAsEqual()
    {
        // Arrange
        var left = new ClassWithPrecisionEqualityAttribute { Value = 10.00 };
        var right = new ClassWithPrecisionEqualityAttribute { Value = 10.04 };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
    }

    [Fact]
    public void ClassWithReferenceEqualityAttribute_RequiresTheSameInstance()
    {
        // Arrange
        var left = new ClassWithReferenceEqualityAttribute { Value = new ReferenceValue("same value") };
        var right = new ClassWithReferenceEqualityAttribute { Value = new ReferenceValue("same value") };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void GetHashCode_ReferenceEqualityMemberMutated_ReturnsSameHashCode()
    {
        // Arrange
        var value = new ReferenceValue("before");
        var instance = new ClassWithReferenceEqualityAttribute { Value = value };
        var hashCodeBefore = instance.GetHashCode();

        // Act
        value.Text = "after";
        var hashCodeAfter = instance.GetHashCode();

        // Assert
        Assert.Equal(hashCodeBefore, hashCodeAfter);
    }

    [Fact]
    public void GetHashCode_ReferenceEqualityMemberIsNull_ReturnsSameHashCode()
    {
        // Arrange
        var left = new ClassWithReferenceEqualityAttribute();
        var right = new ClassWithReferenceEqualityAttribute();

        // Act
        var leftHashCode = left.GetHashCode();
        var rightHashCode = right.GetHashCode();

        // Assert
        Assert.Equal(leftHashCode, rightHashCode);
    }

    [Fact]
    public void ClassWithCustomEqualityAttribute_UsesTheCustomComparer()
    {
        // Arrange
        var left = new ClassWithCustomEqualityAttribute { Value = "SecureHive" };
        var right = new ClassWithCustomEqualityAttribute { Value = "securehive" };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ClassWithOrderedEqualityAttribute_RequiresItemsInTheSameOrder()
    {
        // Arrange
        var left = new ClassWithOrderedEqualityAttribute { Value = ["one", "two"] };
        var right = new ClassWithOrderedEqualityAttribute { Value = ["two", "one"] };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void ClassWithUnorderedEqualityAttribute_AllowsItemsInAnyOrder()
    {
        // Arrange
        var left = new ClassWithUnorderedEqualityAttribute { Value = ["one", "two", "two"] };
        var right = new ClassWithUnorderedEqualityAttribute { Value = ["two", "one", "two"] };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ClassWithSetEqualityAttribute_IgnoresDuplicateItems()
    {
        // Arrange
        var left = new ClassWithSetEqualityAttribute { Value = ["one", "two", "two"] };
        var right = new ClassWithSetEqualityAttribute { Value = ["two", "one"] };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void RecordWithDefaultEqualityAttribute_InExplicitModeComparesTheMarkedProperty()
    {
        // Arrange
        var left = new RecordWithDefaultEqualityAttribute(5);
        var right = new RecordWithDefaultEqualityAttribute(5);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void RecordWithIgnoreEqualityAttribute_DoesNotCompareTheMarkedProperty()
    {
        // Arrange
        var left = new RecordWithIgnoreEqualityAttribute(5);
        var right = new RecordWithIgnoreEqualityAttribute(9);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
    }

    [Fact]
    public void RecordWithStringEqualityAttribute_UsesTheRequestedStringComparison()
    {
        // Arrange
        var left = new RecordWithStringEqualityAttribute("SecureHive");
        var right = new RecordWithStringEqualityAttribute("securehive");

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void RecordWithPrecisionEqualityAttribute_TreatsCloseNumbersAsEqual()
    {
        // Arrange
        var left = new RecordWithPrecisionEqualityAttribute(10.00);
        var right = new RecordWithPrecisionEqualityAttribute(10.04);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
    }

    [Fact]
    public void RecordWithReferenceEqualityAttribute_RequiresTheSameInstance()
    {
        // Arrange
        var left = new RecordWithReferenceEqualityAttribute(new ReferenceValue("same value"));
        var right = new RecordWithReferenceEqualityAttribute(new ReferenceValue("same value"));

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void RecordWithCustomEqualityAttribute_UsesTheCustomComparer()
    {
        // Arrange
        var left = new RecordWithCustomEqualityAttribute("SecureHive");
        var right = new RecordWithCustomEqualityAttribute("securehive");

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void RecordWithOrderedEqualityAttribute_RequiresItemsInTheSameOrder()
    {
        // Arrange
        var left = new RecordWithOrderedEqualityAttribute(["one", "two"]);
        var right = new RecordWithOrderedEqualityAttribute(["two", "one"]);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void RecordWithUnorderedEqualityAttribute_AllowsItemsInAnyOrder()
    {
        // Arrange
        var left = new RecordWithUnorderedEqualityAttribute(["one", "two", "two"]);
        var right = new RecordWithUnorderedEqualityAttribute(["two", "one", "two"]);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void RecordWithSetEqualityAttribute_IgnoresDuplicateItems()
    {
        // Arrange
        var left = new RecordWithSetEqualityAttribute(["one", "two", "two"]);
        var right = new RecordWithSetEqualityAttribute(["two", "one"]);

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }
}
