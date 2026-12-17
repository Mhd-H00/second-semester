namespace CityCapsule.Payment;

using CityCapsule.Interfaces;

/// <summary>
/// Card-based payment (Visa, Mastercard, etc.).
/// Only the last four digits of the card number are stored and displayed.
/// </summary>
public class CardPayment : IPayable
{
    private readonly string _lastFourDigits;

    /// <summary>Card type label, e.g. "Visa" or "Mastercard".</summary>
    public string CardType { get; }

    /// <summary>Creates a CardPayment using only the last four digits.</summary>
    public CardPayment(string lastFourDigits, string cardType = "Visa")
    {
        _lastFourDigits = lastFourDigits;
        CardType = cardType;
    }

    /// <inheritdoc/>
    /// <remarks>Payment is always approved (simulated).</remarks>
    public bool ProcessPayment(decimal amount)
    {
        Console.WriteLine($"  💳 Processing {CardType} card ({GetPaymentInfo()}) — {amount:N0} kr ... Approved ✓");
        return true;
    }

    /// <inheritdoc/>
    public string GetPaymentInfo() => $"{CardType} **** {_lastFourDigits}";
}
