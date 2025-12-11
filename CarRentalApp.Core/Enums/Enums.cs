namespace CarRentalApp.Core.Enums
{
    public enum VehicleStatus
    {
        Available,
        Rented,
        Maintenance,
        Reserved
    }

    public enum RentalStatus
    {
        Pending,
        Confirmed,
        Ongoing,
        Completed,
        Cancelled
    }

    public enum PaymentStatus
    {
        Pending,
        Paid,
        Failed,
        Refunded
    }
}
