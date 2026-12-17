using Xunit;
using CityCapsule.Services;
using CityCapsule.Models;
using CityCapsule.Payment;

namespace CityCapsule.Tests
{
    public class HotelTests
    {
        /// <summary>Test that a valid booking is created when rooms are available.</summary>
        [Fact]
        public void CreateBooking_WithAvailableRoom_ReturnsValidBooking()
        {
            // Arrange
            var hotel = new Hotel("Test Hotel");
            var room = new SingleRoom("101", hasDesk: true);
            hotel.Rooms.Add(room);

            var guest = new RegularGuest("John Doe", "john@example.com");
            hotel.RegisterGuest(guest);

            var payment = new CardPayment("1234567890123456", "Visa");
            var checkIn = DateTime.Today.AddDays(1);
            var checkOut = DateTime.Today.AddDays(3);

            // Act
            var booking = hotel.CreateBooking(guest.GuestId, "101", checkIn, checkOut, payment);

            // Assert
            Assert.NotNull(booking);
            Assert.Equal("101", booking.Room.RoomNumber);
            Assert.Equal(guest.GuestId, booking.Guest.GuestId);
            Assert.Equal(checkIn, booking.CheckInDate);
            Assert.Equal(checkOut, booking.CheckOutDate);
        }

        /// <summary>Test that a room cannot be booked twice for overlapping dates.</summary>
        [Fact]
        public void CreateBooking_WithOccupiedRoom_ThrowsException()
        {
            // Arrange
            var hotel = new Hotel("Test Hotel");
            var room = new SingleRoom("101", hasDesk: true);
            hotel.Rooms.Add(room);

            var guest1 = new RegularGuest("John Doe", "john@example.com");
            var guest2 = new RegularGuest("Jane Smith", "jane@example.com");
            hotel.RegisterGuest(guest1);
            hotel.RegisterGuest(guest2);

            var payment = new CardPayment("1234567890123456", "Visa");
            var checkIn1 = DateTime.Today.AddDays(1);
            var checkOut1 = DateTime.Today.AddDays(3);

            // First booking
            var booking1 = hotel.CreateBooking(guest1.GuestId, "101", checkIn1, checkOut1, payment);

            // Act & Assert - Second booking should throw
            Assert.Throws<Exception>(() =>
                hotel.CreateBooking(guest2.GuestId, "101", checkIn1, checkOut1, payment)
            );
        }

        /// <summary>Test that available rooms are returned for a valid date range.</summary>
        [Fact]
        public void GetAvailableRooms_WithValidDates_ReturnsRooms()
        {
            // Arrange
            var hotel = new Hotel("Test Hotel");
            hotel.Rooms.AddRange(new Room[]
            {
                new SingleRoom("101", hasDesk: true),
                new DoubleRoom("201", hasExtraBed: false),
            });

            var checkIn = DateTime.Today.AddDays(1);
            var checkOut = DateTime.Today.AddDays(3);

            // Act
            var availableRooms = hotel.GetAvailableRooms(checkIn, checkOut);

            // Assert
            Assert.NotNull(availableRooms);
            Assert.Equal(2, availableRooms.Count());
        }

        /// <summary>Test that a guest can be registered.</summary>
        [Fact]
        public void RegisterGuest_WithValidGuest_AddsToHotel()
        {
            // Arrange
            var hotel = new Hotel("Test Hotel");
            var guest = new RegularGuest("Alice Brown", "alice@example.com");

            // Act
            hotel.RegisterGuest(guest);

            // Assert
            Assert.NotNull(guest.GuestId);
            Assert.StartsWith("G", guest.GuestId);
        }

        /// <summary>Test that a booking can be found by ID.</summary>
        [Fact]
        public void FindBooking_WithValidId_ReturnsBooking()
        {
            // Arrange
            var hotel = new Hotel("Test Hotel");
            var room = new SingleRoom("101", hasDesk: true);
            hotel.Rooms.Add(room);

            var guest = new RegularGuest("Bob Wilson", "bob@example.com");
            hotel.RegisterGuest(guest);

            var payment = new CardPayment("1234567890123456", "Visa");
            var booking = hotel.CreateBooking(guest.GuestId, "101", 
                DateTime.Today.AddDays(1), DateTime.Today.AddDays(2), payment);

            // Act
            var foundBooking = hotel.FindBooking(booking.BookingId);

            // Assert
            Assert.NotNull(foundBooking);
            Assert.Equal(booking.BookingId, foundBooking.BookingId);
        }

        /// <summary>Test that a booking cannot be found with invalid ID.</summary>
        [Fact]
        public void FindBooking_WithInvalidId_ReturnsNull()
        {
            // Arrange
            var hotel = new Hotel("Test Hotel");

            // Act
            var booking = hotel.FindBooking("INVALID");

            // Assert
            Assert.Null(booking);
        }

        /// <summary>Test VIP guest receives discount.</summary>
        [Fact]
        public void VipGuest_AppliesDiscount()
        {
            // Arrange
            var guest = new VipGuest("VIP Guest", "vip@example.com");
            decimal basePrice = 1000m;

            // Act
            decimal discountedPrice = guest.GetDiscount(basePrice);

            // Assert
            Assert.True(discountedPrice < basePrice, "VIP guest should receive a discount");
        }

        /// <summary>Test that regular guest does not receive discount.</summary>
        [Fact]
        public void RegularGuest_NoDiscount()
        {
            // Arrange
            var guest = new RegularGuest("Regular Guest", "regular@example.com");
            decimal basePrice = 1000m;

            // Act
            decimal price = guest.GetDiscount(basePrice);

            // Assert
            Assert.Equal(basePrice, price);
        }
    }
}