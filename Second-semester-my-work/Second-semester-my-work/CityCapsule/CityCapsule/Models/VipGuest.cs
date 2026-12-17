namespace CityCapsule.Models;

/// <summary>
/// A VIP hotel guest who receives a 15 % discount on all rooms.
/// Can hold up to 10 active bookings and accumulates loyalty points.
/// </summary>
public class VipGuest : Guest
{
    /// <summary>Loyalty points — increases by 10 for each new booking made.</summary>
    public int LoyaltyPoints { get; private set; }

    /// <inheritdoc/>
    public override int MaxActiveBookings => 10;

    /// <summary>Creates a new VIP guest.</summary>
    public VipGuest(string name, string email) : base(name, email) { }

    /// <summary>
    /// VIP guests receive a 15 % discount on the base price.
    /// E.g. 1 000 kr → 850 kr.
    /// </summary>
    public override decimal GetDiscount(decimal basePrice) => basePrice * 0.85m;

    /// <summary>Awards 10 loyalty points for each booking. Called by Hotel.CreateBooking().</summary>
    public void AddLoyaltyPoints()
    {
        LoyaltyPoints += 10;
        Console.WriteLine($"  🌟 {Name} now has {LoyaltyPoints} loyalty points.");
    }
}
