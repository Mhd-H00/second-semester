namespace CityCapsule.Models;

/// <summary>
/// A standard hotel guest with no discount.
/// Can hold a maximum of 3 active bookings at any time.
/// </summary>
public class RegularGuest : Guest
{
    /// <inheritdoc/>
    public override int MaxActiveBookings => 3;

    /// <summary>Creates a new regular guest.</summary>
    public RegularGuest(string name, string email) : base(name, email) { }

    /// <summary>
    /// Regular guests receive no discount — the base price is returned unchanged.
    /// </summary>
    public override decimal GetDiscount(decimal basePrice) => basePrice;
}
