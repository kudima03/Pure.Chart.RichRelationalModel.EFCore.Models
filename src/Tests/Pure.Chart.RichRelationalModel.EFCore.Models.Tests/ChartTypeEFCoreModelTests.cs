using Pure.Chart.RelationalModel.Abstractions;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Chart.RichRelationalModel.EFCore.Models.Tests;

public sealed record ChartTypeEFCoreModelTests
{
    [Fact]
    public void ConstructorAssignsId()
    {
        IGuid id = new Guid();
        IString name = new String("Line");

        IChartTypeRelationalModel model = new ChartTypeEFCoreModel(id, name);

        Assert.Equal(id.GuidValue, model.Id.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsName()
    {
        IGuid id = new Guid();
        IString name = new String("Line");

        IChartTypeRelationalModel model = new ChartTypeEFCoreModel(id, name);

        Assert.Equal(name.TextValue, model.Name.TextValue);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        ChartTypeEFCoreModel a = new ChartTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );
        ChartTypeEFCoreModel b = new ChartTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => a.Equals(b));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        ChartTypeEFCoreModel model = new ChartTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        ChartTypeEFCoreModel model = new ChartTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        ChartTypeEFCoreModel model = new ChartTypeEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
