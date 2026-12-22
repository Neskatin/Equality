using SecureHive.Equality.Generator.Test.TestTypes.InheritanceEquality;

namespace SecureHive.Equality.Generator.Test;

public sealed class InheritanceEqualityTests
{
    [Fact]
    public void Equals_BaseAndDerivedRecord_ReturnsFalseInBothDirections()
    {
        // Arrange
        var baseRecord = new BaseRecord(5);
        BaseRecord derivedRecord = new DerivedRecord(5, "derived");

        // Act
        var baseEqualsDerived = baseRecord.Equals(derivedRecord);
        var derivedEqualsBase = derivedRecord.Equals(baseRecord);

        // Assert
        Assert.False(baseEqualsDerived);
        Assert.False(derivedEqualsBase);
    }

    [Fact]
    public void Equals_DerivedRecordsWithSameValues_ReturnsTrue()
    {
        // Arrange
        BaseRecord left = new DerivedRecord(5, "derived");
        BaseRecord right = new DerivedRecord(5, "derived");

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void Inequalities_BaseAndDerivedRecord_ReportsTypeDifference()
    {
        // Arrange
        var baseRecord = new BaseRecord(5);
        var derivedRecord = new DerivedRecord(5, "derived");

        // Act
        var inequalities = BaseRecord.EqualityComparer.Default.Inequalities(baseRecord, derivedRecord);

        // Assert
        Assert.Single(inequalities);
    }

    [Fact]
    public void Equals_HiddenBasePropertyDiffers_ReturnsFalse()
    {
        // Arrange
        var left = new ClassHidingBaseValue(baseValue: 1) { Value = 5 };
        var right = new ClassHidingBaseValue(baseValue: 2) { Value = 5 };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.False(equals);
    }

    [Fact]
    public void Equals_HiddenBasePropertyMatches_ReturnsTrue()
    {
        // Arrange
        var left = new ClassHidingBaseValue(baseValue: 1) { Value = 5 };
        var right = new ClassHidingBaseValue(baseValue: 1) { Value = 5 };

        // Act
        var equals = left.Equals(right);

        // Assert
        Assert.True(equals);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void Inequalities_HiddenBasePropertyDiffers_ReportsBaseValues()
    {
        // Arrange
        var left = new ClassHidingBaseValue(baseValue: 1) { Value = 5 };
        var right = new ClassHidingBaseValue(baseValue: 2) { Value = 5 };

        // Act
        var inequalities = ClassHidingBaseValue.EqualityComparer.Default.Inequalities(left, right);

        // Assert
        var inequality = Assert.Single(inequalities);
        Assert.Equal(1, inequality.Left);
        Assert.Equal(2, inequality.Right);
    }
}
