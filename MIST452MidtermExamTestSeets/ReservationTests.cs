using Moq;
using Xunit;
using MIST452MidtermExamClassLibrarySeets;
using MIST452MidtermExamMVCSeets.Controllers;
using MIST452MidtermExamMVCSeets.Models;

namespace MIST452MidtermExamTestSeets
{
    public class ReservationTests
    {
        private readonly Mock<IReservationRepo> mockReservationRepo;
        private readonly Mock<IRoomRepo> mockRoomRepo;
        private readonly Mock<IAppUserRepo> mockAppUserRepo;
        private readonly ReservationController controller;

        private readonly AppUser user;
        private readonly Hotel hotel;
        private readonly Room room;

        public ReservationTests()
        {
            this.mockReservationRepo = new Mock<IReservationRepo>();
            this.mockRoomRepo = new Mock<IRoomRepo>();
            this.mockAppUserRepo = new Mock<IAppUserRepo>();

            this.controller = new ReservationController(this.mockReservationRepo.Object, this.mockRoomRepo.Object, this.mockAppUserRepo.Object);

            this.user = new AppUser("Test", "User", "test@mix.wvu.edu") { AppUserID = 1 };
            this.hotel = new Hotel("Straughn Inn", "123 High St, Morgantown, WV", "Pool, Gym") { HotelID = 1 };
            this.room = new Room(this.hotel, "101", "King", 100m) { RoomID = 10 };

            this.mockAppUserRepo.Setup(m => m.FindCurrentUser()).Returns(this.user);
            this.mockRoomRepo.Setup(m => m.FindRoom(this.room.RoomID)).Returns(this.room);
        }

        [Fact]
        public void ShouldBookReservation()
        {
            DateTime checkIn = DateTime.Today.AddDays(1);
            DateTime checkOut = DateTime.Today.AddDays(4);

            this.mockReservationRepo.Setup(m => m.GetReservationsByRoom(this.room.RoomID)).Returns(new List<Reservation>());

            Reservation? savedReservation = null;
            this.mockReservationRepo.Setup(m => m.AddReservation(It.IsAny<Reservation>()))
                .Callback<Reservation>(r => savedReservation = r);

            this.controller.BookReservation(this.hotel.HotelID, this.room.RoomID, checkIn, checkOut, true);

            this.mockReservationRepo.Verify(m => m.AddReservation(It.IsAny<Reservation>()), Times.Once);
            Assert.NotNull(savedReservation);
            Assert.Equal(350m, savedReservation!.Cost);
            Assert.True(savedReservation.HasInsurance);
            Assert.Equal("New", savedReservation.Status);
            Assert.Equal(this.user, savedReservation.AppUser);
            Assert.Equal(this.room, savedReservation.Room);
            Assert.Equal(this.hotel, savedReservation.Hotel);
        }

        [Theory]
        [InlineData(5, 2)]
        [InlineData(-2, 1)]
        [InlineData(3, 3)]
        public void ShouldNotBookReservationInvalidInput(int checkInDaysFromToday, int checkOutDaysFromToday)
        {
            DateTime checkIn = DateTime.Today.AddDays(checkInDaysFromToday);
            DateTime checkOut = DateTime.Today.AddDays(checkOutDaysFromToday);

            this.mockReservationRepo.Setup(m => m.GetReservationsByRoom(this.room.RoomID)).Returns(new List<Reservation>());

            this.controller.BookReservation(this.hotel.HotelID, this.room.RoomID, checkIn, checkOut, false);

            this.mockReservationRepo.Verify(m => m.AddReservation(It.IsAny<Reservation>()), Times.Never);
        }

        [Fact]
        public void ShouldNotBookReservationRoomBooked()
        {
            Reservation existing = new Reservation(
                new AppUser("Other", "Guest", "other@mix.wvu.edu"),
                this.hotel,
                this.room,
                DateTime.Today.AddDays(2),
                DateTime.Today.AddDays(5),
                300m,
                false)
            {
                Status = "Approved"
            };

            this.mockReservationRepo.Setup(m => m.GetReservationsByRoom(this.room.RoomID)).Returns(new List<Reservation> { existing });

            this.controller.BookReservation(this.hotel.HotelID, this.room.RoomID, DateTime.Today.AddDays(1), DateTime.Today.AddDays(3), false);

            this.mockReservationRepo.Verify(m => m.AddReservation(It.IsAny<Reservation>()), Times.Never);
        }

        [Fact]
        public void ShouldEditReservation()
        {
            Reservation reservation = new Reservation(
                this.user,
                this.hotel,
                this.room,
                DateTime.Today.AddDays(1),
                DateTime.Today.AddDays(3),
                200m,
                false)
            {
                ReservationID = 5,
                Status = "New"
            };

            this.mockReservationRepo.Setup(m => m.FindReservation(5)).Returns(reservation);

            this.controller.EditReservationStatus(5, "Approved");

            this.mockReservationRepo.Verify(m => m.EditReservation(It.Is<Reservation>(r => r.ReservationID == 5 && r.Status == "Approved")), Times.Once);
        }
    }
}