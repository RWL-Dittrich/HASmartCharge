namespace HASmartCharge.Backend.Services.Mqtt;

/// <summary>
/// The shared enable/disable rule for the manual Start/Stop charging buttons. Used by the MQTT
/// publisher (to drive each button's HA availability topic) and mirrored by the dashboard
/// (DashboardPage.tsx), so HA and the web UI can never disagree about when a press makes sense.
///
/// Connector status strings are <see cref="Telemetry.ConnectorState"/> names, which both the OCPP
/// adapter and the Zaptec poller produce — so the rule is charger-neutral.
/// </summary>
public static class MqttChargeButtonRule
{
    private const string Preparing = "Preparing";
    private const string Charging = "Charging";
    private const string SuspendedEvse = "SuspendedEVSE";

    /// <summary>
    /// Start is possible when the cable is in and charging is not already running: <c>Preparing</c>
    /// (plugged, waiting) or <c>SuspendedEVSE</c> (paused by us / by the charger).
    ///
    /// <c>SuspendedEV</c> is deliberately excluded — that is the car having ended the session itself,
    /// which <c>ChargeControlService</c> already refuses to resume on Zaptec.
    /// </summary>
    public static bool CanStart(bool isConnected, string? connectorStatus) =>
        isConnected
        && (string.Equals(connectorStatus, Preparing, StringComparison.OrdinalIgnoreCase)
            || string.Equals(connectorStatus, SuspendedEvse, StringComparison.OrdinalIgnoreCase));

    /// <summary>Stop is possible only while actually charging.</summary>
    public static bool CanStop(bool isConnected, string? connectorStatus) =>
        isConnected && string.Equals(connectorStatus, Charging, StringComparison.OrdinalIgnoreCase);
}
