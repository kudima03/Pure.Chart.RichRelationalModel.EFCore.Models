using Pure.Chart.RelationalModel.Abstractions;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Chart.RichRelationalModel.EFCore.Models.Tests;

public sealed record AxisEFCoreModelTests
{
    [Fact]
    public void ConstructorAssignsId()
    {
        IGuid id = new Guid();
        IString legend = new String("legend");

        IAxisRelationalModel model = new AxisEFCoreModel(id, legend);

        Assert.Equal(id.GuidValue, model.Id.GuidValue);
    }

    [Fact]
    public void ConstructorAssignsLegend()
    {
        IGuid id = new Guid();
        IString legend = new String("legend");

        IAxisRelationalModel model = new AxisEFCoreModel(id, legend);

        Assert.Equal(legend.TextValue, model.Legend.TextValue);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        AxisEFCoreModel a = new AxisEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );
        AxisEFCoreModel b = new AxisEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => a.Equals(b));
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        AxisEFCoreModel model = new AxisEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        AxisEFCoreModel model = new AxisEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(() => model.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        AxisEFCoreModel model = new AxisEFCoreModel(
            new ComparableGuid(),
            new ComparableString()
        );

        _ = Assert.Throws<NotSupportedException>(model.ToString);
    }
}
