using HASmartCharge.Backend.Services.Mqtt;

namespace HASmartCharge.Backend.Tests;

public class MqttChargeButtonRuleTests
{
    [Theory]
    [InlineData("Preparing", true)]      // plugged in, waiting
    [InlineData("SuspendedEVSE", true)]  // paused by us / the charger
    [InlineData("Charging", false)]      // already running
    [InlineData("SuspendedEV", false)]   // the car ended the session itself
    [InlineData("Available", false)]     // nothing plugged in
    [InlineData("Finishing", false)]
    [InlineData("Unavailable", false)]
    [InlineData("Faulted", false)]
    [InlineData(null, false)]
    public void CanStart_only_when_plugged_in_and_not_charging(string? status, bool expected)
    {
        Assert.Equal(expected, MqttChargeButtonRule.CanStart(isConnected: true, status));
    }

    [Theory]
    [InlineData("Charging", true)]
    [InlineData("Preparing", false)]
    [InlineData("SuspendedEVSE", false)]
    [InlineData("SuspendedEV", false)]
    [InlineData("Available", false)]
    [InlineData(null, false)]
    public void CanStop_only_while_charging(string? status, bool expected)
    {
        Assert.Equal(expected, MqttChargeButtonRule.CanStop(isConnected: true, status));
    }

    [Fact]
    public void Neither_button_is_enabled_while_the_charger_is_disconnected()
    {
        Assert.False(MqttChargeButtonRule.CanStart(isConnected: false, "Preparing"));
        Assert.False(MqttChargeButtonRule.CanStop(isConnected: false, "Charging"));
    }
}
