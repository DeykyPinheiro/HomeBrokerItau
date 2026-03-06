using AutoFixture;
using AutoFixture.AutoMoq;
using AutoFixture.Xunit2;

namespace HomeBrokerItau.UnitTests.TestHelpers;

public class AutoMoqDataAttribute : AutoDataAttribute
{
    public AutoMoqDataAttribute() : base(() =>
    {
        var fixture = new Fixture();
        fixture.Customize(new AutoMoqCustomization());
        return fixture;
    })
    { }
}
