namespace Demo
{
    // Exposes the current tracking status without depending on a shipment subtype.
    internal interface ITrackable
    {
        string GetTrackingStatus();
    }
}
