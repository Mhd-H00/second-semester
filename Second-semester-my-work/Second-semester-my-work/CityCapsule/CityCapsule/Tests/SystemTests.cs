namespace CityCapsule.Tests;

using CityCapsule.Models;
using CityCapsule.Payment;
using CityCapsule.Services;

/// <summary>
/// Automated system tests that run at startup.
/// Each test prints PASSED or FAILED to the console.
/// No external test framework is required.
/// </summary>
public static class SystemTests
{
    private static int _passed;
    private static int _failed;

    /// <summary>Runs all tests and prints a summary.</summary>
    public static void RunAll()
    {
        _passed = 0;
        _failed = 0;

        string border = new string('═', 62);
        Console.WriteLine("\n" + border);
        Console.WriteLine("  🧪  RUNNING SYSTEM TESTS  —  City Capsule Hotel");
        Console.WriteLine(border);
        Console.WriteLine();

        Test1_VipDiscount();
        Test2_BookingTotalPrice();
        Test3_OccupiedRoomCannotBeBooked();
        Test4_CheckOutRestoresAvailability();
        Test5_Bonus_RegularGuestMaxBookings();
        Test6_CheckInFlow();

        Console.WriteLine();
        Console.WriteLine("  " + new string('─', 60));
        Console.WriteLine($"  Results:  {_passed} PASSED  |  {_failed} FAILED");
        Console.WriteLine(border + "\n");
    }

    // ── Helper ────────────────────────────────────────────────────────────────

    private static void Assert(string testName, bool condition)
    {
        if (condition)
        {
            Console.WriteLine($"  ✅  PASSED  —  {testName}");
            _passed++;
        }
        else
        {
            Console.WriteLine($"  ❌  FAILED  —  {testName}");
            _failed++;
        }
    }

    // ── Test 1 ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Test 1: VipGuest.GetDiscount() must return 15 % off.
    /// 1 000 kr base → 850 kr expected.
    /// </summary>
    private static void Test1_VipDiscount()
    {
        var vip    = new VipGuest("VIP Tester", "vip.test@test.com");
        decimal result = vip.GetDiscount(1000m);
        Assert("VipGuest.GetDiscount(1000) == 850", result == 850m);
    }

    // ── Test 2 ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Test 2: Booking.CalculateTotalPrice() = nights × price, with discount applied.
    /// DoubleRoom (1200 kr) × 3 nights, RegularGuest (no discount) = 3600 kr.
    /// </summary>
    private static void Test2_BookingTotalPrice()
    {
        var room    = new DoubleRoom("T01");
        var guest   = new RegularGuest("Regular Tester", "regular.test@test.com");
        var payment = new CardPayment("1234", "Visa");
        var booking = new Booking(
            room, guest,
            DateTime.Today.AddDays(10),
            DateTime.Today.AddDays(13),   // 3 nights
            payment);

        Assert("Booking total: DoubleRoom × 3 nights (no discount) == 3600 kr",
               booking.CalculateTotalPrice() == 3600m);
    }

    // ── Test 3 ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Test 3: Hotel.CreateBooking() must throw when the room is already occupied.
    /// </summary>
    private static void Test3_OccupiedRoomCannotBeBooked()
    {
        var hotel   = new Hotel("Test Hotel");
        var room    = new SingleRoom("T02");
        var guest   = new RegularGuest("Occupied Tester", "occ.test@test.com");
        var payment = new CardPayment("5678", "Mastercard");

        hotel.Rooms.Add(room);
        hotel.RegisterGuest(guest);

        var ci = DateTime.Today.AddDays(1);
        var co = DateTime.Today.AddDays(3);

        // First booking occupies the room
        hotel.CreateBooking(guest.GuestId, "T02", ci, co, payment);

        // Second booking on the same room should throw
        bool threw = false;
        try
        {
            hotel.CreateBooking(guest.GuestId, "T02", ci, co, payment);
        }
        catch (InvalidOperationException)
        {
            threw = true;
        }

        Assert("Hotel.CreateBooking() throws for occupied room", threw);
    }

    // ── Test 4 ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Test 4: After CheckOut(), the room must be available again (IsAvailable == true).
    /// </summary>
    private static void Test4_CheckOutRestoresAvailability()
    {
        var room    = new Suite("T03");
        var guest   = new RegularGuest("Checkout Tester", "co.test@test.com");
        var payment = new VippsPayment("99999999");

        var booking = new Booking(
            room, guest,
            DateTime.Today.AddDays(1),
            DateTime.Today.AddDays(2),
            payment);

        booking.ProcessPayment();
        booking.CheckIn();
        bool occupiedAfterCheckIn = !room.IsAvailable;   // expect true

        booking.CheckOut();
        bool freeAfterCheckOut = room.IsAvailable;        // expect true

        Assert("CheckOut() sets room.IsAvailable = true",
               occupiedAfterCheckIn && freeAfterCheckOut);
    }

    // ── Bonus Test 5 ──────────────────────────────────────────────────────────

    /// <summary>
    /// Bonus Test 5: A RegularGuest must not be able to exceed 3 active bookings.
    /// </summary>
    private static void Test5_Bonus_RegularGuestMaxBookings()
    {
        var hotel = new Hotel("Bonus Test Hotel");
        var guest = new RegularGuest("Max Bookings", "max.book@test.com");
        hotel.RegisterGuest(guest);

        // Fill up to the limit of 3
        for (int i = 1; i <= 3; i++)
        {
            var r = new SingleRoom($"B0{i}");
            hotel.Rooms.Add(r);
            hotel.CreateBooking(
                guest.GuestId, $"B0{i}",
                DateTime.Today.AddDays(i),
                DateTime.Today.AddDays(i + 1),
                new CardPayment("0000"));
        }

        // 4th booking must be rejected
        var extraRoom = new SingleRoom("B04");
        hotel.Rooms.Add(extraRoom);

        bool threw = false;
        try
        {
            hotel.CreateBooking(
                guest.GuestId, "B04",
                DateTime.Today.AddDays(10),
                DateTime.Today.AddDays(11),
                new CardPayment("0000"));
        }
        catch (InvalidOperationException)
        {
            threw = true;
        }

        Assert("BONUS — RegularGuest cannot exceed 3 active bookings", threw);
    }

    // ── Test 6 ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Test 6: CheckInFlow must process payment first, then check-in.
    /// </summary>
    private static void Test6_CheckInFlow()
    {
        var hotel = new Hotel("Test Hotel");
        var room = new SingleRoom("T04");
        var guest = new RegularGuest("Checkin Tester", "checkin.test@test.com");
        var payment = new CardPayment("1234", "Visa");

        hotel.Rooms.Add(room);
        hotel.RegisterGuest(guest);

        var booking = new Booking(
            room, guest,
            DateTime.Today,
            DateTime.Today.AddDays(2),
            payment);

        // Process payment first
        booking.ProcessPayment();

        // Room should be available before check-in
        bool availableBeforeCheckIn = room.IsAvailable;

        // Check in
        booking.CheckIn();

        // Room should be occupied after check-in
        bool occupiedAfterCheckIn = !room.IsAvailable;
        bool markedAsCheckedIn = booking.IsCheckedIn;

        Assert("CheckIn: IsPaid && IsCheckedIn == true && room occupied",
               booking.IsPaid && markedAsCheckedIn && occupiedAfterCheckIn && availableBeforeCheckIn);
    }
}
