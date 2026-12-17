namespace CityCapsule.Payment;

using CityCapsule.Interfaces;

/// <summary>
/// Norwegian Vipps mobile-payment method.
/// Linked to the guest's phone number.
/// </summary>
public class VippsPayment : IPayable
{
    /// <summary>The Vipps-registered phone number.</summary>
    public string PhoneNumber { get; }

    /// <summary>Creates a VippsPayment for the specified phone number.</summary>
    public VippsPayment(string phoneNumber)
    {
        PhoneNumber = phoneNumber;
    }

    /// <inheritdoc/>
    /// <remarks>Payment is always approved (simulated).</remarks>
    public bool ProcessPayment(decimal amount)
    {
        Console.WriteLine($"  📱 Processing Vipps ({PhoneNumber}) — {amount:N0} kr ... Approved ✓");
        return true;
    }

    /// <inheritdoc/>
    public string GetPaymentInfo() => $"Vipps ({PhoneNumber})";
}
