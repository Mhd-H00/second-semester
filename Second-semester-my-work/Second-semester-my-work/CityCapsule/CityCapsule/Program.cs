// ============================================================
//  City Capsule Hotel — Main Entry Point
//  Backend-programmering, Arbeidskrav 2
// ============================================================

using CityCapsule;
using CityCapsule.Interfaces;
using CityCapsule.Models;
using CityCapsule.Payment;
using CityCapsule.Services;
using CityCapsule.Tests;

// ── Step 1: Automated Tests ──────────────────────────────────
SystemTests.RunAll();

Console.Write("  Press Enter to continue to City Capsule...");
Console.ReadLine();
Console.Clear();

// ── Step 2: Language Selection ───────────────────────────────
LanguageManager.SelectLanguage();

// ── Step 3: Initialise Hotel with Sample Data ────────────────
Guest.ResetIdCounter();  // Reset to ensure demo guests are always G001, G002
var hotel = new Hotel("City Capsule");
SeedHotel(hotel);

// ── Step 4: Main Menu Loop ───────────────────────────────────
bool running = true;

while (running)
{
    Console.Clear();
    Console.WriteLine(LanguageManager.Get("hotel_banner"));
    Console.WriteLine();
    Console.WriteLine(LanguageManager.Get("main_menu_title"));
    Console.WriteLine(LanguageManager.Get("menu_1"));
    Console.WriteLine(LanguageManager.Get("menu_2"));
    Console.WriteLine(LanguageManager.Get("menu_3"));
    Console.WriteLine(LanguageManager.Get("menu_4"));
    Console.WriteLine(LanguageManager.Get("menu_5"));
    Console.WriteLine(LanguageManager.Get("menu_6"));
    Console.WriteLine(LanguageManager.Get("menu_7"));
    Console.WriteLine(LanguageManager.Get("menu_0"));
    Console.WriteLine();
    Console.Write(LanguageManager.Get("choose_option"));

    string? choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    try
    {
        switch (choice)
        {
            case "1": HandleShowRooms(hotel); break;
            case "2": HandleCreateBooking(hotel); break;
            case "3": AutoCheckInMachine.Run(hotel); break;
            case "4": HandleCheckOut(hotel); break;
            case "5": HandleMyBookings(hotel); break;
            case "6": HandleRegisterGuest(hotel); break;
            case "7": HandleCancelBooking(hotel); break;
            case "0": running = false; break;
            default:
                Console.WriteLine(LanguageManager.Get("invalid_input"));
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  ✗  {ex.Message}");
    }

    if (running)
    {
        Console.Write(LanguageManager.Get("press_enter"));
        Console.ReadLine();
    }
}

Console.WriteLine(LanguageManager.Get("goodbye"));

// ════════════════════════════════════════════════════════════
//  MENU HANDLER METHODS
// ════════════════════════════════════════════════════════════

/// <summary>Option 1 — Show available rooms for a date range.</summary>
static void HandleShowRooms(Hotel hotel)
{
    Console.Write(LanguageManager.Get("enter_checkin"));
    string? ci = Console.ReadLine();
    Console.Write(LanguageManager.Get("enter_checkout"));
    string? co = Console.ReadLine();

    if (!TryParseDate(ci, out DateTime checkIn) || !TryParseDate(co, out DateTime checkOut))
    {
        Console.WriteLine(LanguageManager.Get("invalid_input"));
        return;
    }

    var rooms = hotel.GetAvailableRooms(checkIn, checkOut);

    Console.WriteLine($"\n{LanguageManager.Get("available_rooms_header")}  " +
                      $"({checkIn:dd.MM} – {checkOut:dd.MM})");
    Console.WriteLine("  " + new string('─', 60));

    if (!rooms.Any())
    {
        Console.WriteLine(LanguageManager.Get("no_rooms"));
        return;
    }

    foreach (var room in rooms)
        room.DisplayRoomInfo();
}

/// <summary>Option 2 — Create a new booking and send confirmation email.</summary>
static void HandleCreateBooking(Hotel hotel)
{
    Console.Write(LanguageManager.Get("enter_guest_id"));
    string guestId = Console.ReadLine()?.Trim().ToUpper() ?? "";

    Console.Write(LanguageManager.Get("enter_room_number"));
    string roomNumber = Console.ReadLine()?.Trim().ToUpper() ?? "";

    Console.Write(LanguageManager.Get("enter_checkin"));
    string? ci = Console.ReadLine();
    Console.Write(LanguageManager.Get("enter_checkout"));
    string? co = Console.ReadLine();

    if (!TryParseDate(ci, out DateTime checkIn) || !TryParseDate(co, out DateTime checkOut))
    {
        Console.WriteLine(LanguageManager.Get("invalid_input"));
        return;
    }

    var payment = CollectPaymentMethod();
    if (payment is null) return;
    Booking booking1 = hotel.CreateBooking(guestId, roomNumber, checkIn, checkOut, payment!);
    var booking = booking1;

    // Send the rich confirmation email with all hotel services
    EmailService.SendBookingConfirmation(booking);
}

/// <summary>Option 4 — Check out a guest.</summary>
static void HandleCheckOut(Hotel hotel)
{
    Console.Write(LanguageManager.Get("booking_id"));
    string? bookingId = Console.ReadLine()?.Trim().ToUpper();

    var booking = hotel.FindBooking(bookingId ?? "");
    if (booking == null)
    {
        Console.WriteLine(LanguageManager.Get("booking_not_found"));
        return;
    }

    if (!booking.IsCheckedIn)
    {
        Console.WriteLine(LanguageManager.Get("not_checked_in"));
        return;
    }

    booking.CheckOut();
    booking.Guest.ActiveBookings.Remove(booking);
    
    // AUTO-SAVE: Save bookings to CSV after check-out
    CsvService.SaveBookings(hotel.BookingHistory);
}

/// <summary>Option 5 — Show all active bookings for a guest.</summary>
static void HandleMyBookings(Hotel hotel)
{
    Console.Write(LanguageManager.Get("enter_guest_id"));
    string? guestId = Console.ReadLine()?.Trim().ToUpper();
    hotel.GetGuestBookings(guestId ?? "");
}

/// <summary>Option 6 — Register a new guest (Regular or VIP).</summary>
static void HandleRegisterGuest(Hotel hotel)
{
    Console.Write(LanguageManager.Get("enter_name"));
    string name = Console.ReadLine() ?? "";

    Console.Write(LanguageManager.Get("enter_email"));
    string email = Console.ReadLine() ?? "";

    Console.Write(LanguageManager.Get("guest_type"));
    string? typeChoice = Console.ReadLine()?.Trim();

    Guest guest = typeChoice == "2"
        ? new VipGuest(name, email)
        : new RegularGuest(name, email);

    hotel.RegisterGuest(guest);
    Console.WriteLine($"\n  Your Guest ID: {guest.GuestId}");

    if (guest is VipGuest)
        Console.WriteLine(LanguageManager.Get("vip_welcome"));
}

/// <summary>Option 7 — Cancel a booking.</summary>
static void HandleCancelBooking(Hotel hotel)
{
    Console.Write(LanguageManager.Get("booking_id"));
    string? bookingId = Console.ReadLine()?.Trim().ToUpper();
    hotel.CancelBooking(bookingId ?? "");
}

// ════════════════════════════════════════════════════════════
//  UTILITY HELPERS
// ════════════════════════════════════════════════════════════

/// <summary>Prompts for and returns a payment method via IPayable.</summary>
static IPayable? CollectPaymentMethod()
{
    Console.Write(LanguageManager.Get("payment_method"));
    string? pm = Console.ReadLine()?.Trim();

    if (pm == "1")
    {
        Console.Write(LanguageManager.Get("card_number"));
        string digits = Console.ReadLine() ?? "0000";

        Console.Write(LanguageManager.Get("card_type"));
        string cardType = Console.ReadLine() ?? "Visa";

        return new CardPayment(digits, cardType);
    }

    if (pm == "2")
    {
        Console.Write(LanguageManager.Get("phone_number"));
        string phone = Console.ReadLine() ?? "";
        return new VippsPayment(phone);
    }

    Console.WriteLine(LanguageManager.Get("invalid_input"));
    return null;
}

/// <summary>Tries to parse a date string in dd.MM.yyyy format.</summary>
static bool TryParseDate(string? input, out DateTime result) =>
    DateTime.TryParseExact(
        input,
        "dd.MM.yyyy",
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None,
        out result);

// ════════════════════════════════════════════════════════════
//  SEED DATA  —  pre-loaded rooms and sample guests
// ════════════════════════════════════════════════════════════

/// <summary>Populates the hotel with rooms and two demo guests.</summary>
static void SeedHotel(Hotel hotel)
{
    // Rooms — various types to demonstrate polymorphism
    hotel.Rooms.AddRange(new Room[]
    {
        new SingleRoom("101", hasDesk: true),
        new SingleRoom("102", hasDesk: false),
        new DoubleRoom("201", hasExtraBed: false),
        new DoubleRoom("202", hasExtraBed: true),
        new Suite("301", hasJacuzzi: true,  hasLounge: true),
        new Suite("302", hasJacuzzi: false, hasLounge: true),
    });

    // Sample guests
    var regular = new RegularGuest("Kari Nordmann", "kari@citycapsule.no");
    var vip = new VipGuest("Lars Olsen", "lars@citycapsule.no");

    hotel.RegisterGuest(regular);
    hotel.RegisterGuest(vip);

    // Sample booking for demo check-in (today, paid)
    var payment = new CardPayment("1234", "Visa");
    var booking = hotel.CreateBooking(
        regular.GuestId, "101",
        DateTime.Today, DateTime.Today.AddDays(1),
        payment);

    Console.WriteLine("\n  Demo guests loaded:");
    Console.WriteLine($"    Regular Guest — {regular.GuestId}  ({regular.Name})");
    Console.WriteLine($"    VIP Guest     — {vip.GuestId}  ({vip.Name})");
    Console.WriteLine();
    Console.WriteLine("  Demo booking created:");
    Console.WriteLine($"    {booking.BookingId} — Room {booking.Room.RoomNumber} for {regular.Name}");
    Console.WriteLine($"    Check-in: {booking.CheckInDate:dd.MM.yyyy}, Paid: {booking.IsPaid}");
    Console.WriteLine();
}