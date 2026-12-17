namespace CityCapsule.Interfaces;

/// <summary>
/// Interface that all payment methods must implement.
/// Booking uses this interface rather than any concrete payment class.
/// </summary>
public interface IPayable
{
    /// <summary>Simulates processing a payment. Returns true on success.</summary>
    bool ProcessPayment(decimal amount);

    /// <summary>Returns a human-readable description of the payment method.</summary>
    string GetPaymentInfo();
}
