using Microsoft.AspNetCore.Mvc;
using MIST452MidtermExamClassLibrarySeets;
using MIST452MidtermExamMVCSeets.Models;

namespace MIST452MidtermExamMVCSeets.Controllers
{
    public class ReservationController : Controller
    {
        // flat $50 per reservation
        private const decimal InsuranceCost = 50m;
        private static readonly string[] ValidStatuses = { "New", "Approved", "Checked In", "Checked Out", "Cancelled" };

        private readonly IReservationRepo iReservationRepo;
        private readonly IRoomRepo iRoomRepo;
        private readonly IAppUserRepo iAppUserRepo;

        public ReservationController(IReservationRepo reservationRepo, IRoomRepo roomRepo, IAppUserRepo appUserRepo)
        {
            this.iReservationRepo = reservationRepo;
            this.iRoomRepo = roomRepo;
            this.iAppUserRepo = appUserRepo;
        }

        public IActionResult BookReservation(int hotelId, int roomId, DateTime checkInDate, DateTime checkOutDate, bool hasInsurance)
        {
            AppUser user = this.iAppUserRepo.FindCurrentUser();
            if (user == null)
            {
                return Unauthorized();
            }

            Room room = this.iRoomRepo.FindRoom(roomId);
            if (room == null)
            {
                return NotFound();
            }

            if (room.Hotel == null || room.Hotel.HotelID != hotelId)
            {
                return BadRequest();
            }

            if (checkInDate.Date < DateTime.Today || checkOutDate.Date <= checkInDate.Date)
            {
                return BadRequest();
            }

            List<Reservation> roomReservations = this.iReservationRepo.GetReservationsByRoom(roomId);
            bool alreadyBooked = roomReservations.Any(r =>
                r.Status != "Cancelled"
                && checkInDate.Date < r.CheckOutDate.Date
                && checkOutDate.Date > r.CheckInDate.Date);

            if (alreadyBooked)
            {
                return BadRequest();
            }

            int nights = (checkOutDate.Date - checkInDate.Date).Days;
            decimal cost = nights * room.PricePerNight;
            if (hasInsurance)
            {
                cost += InsuranceCost;
            }

            Reservation reservation = new Reservation(user, room.Hotel, room, checkInDate, checkOutDate, cost, hasInsurance);
            this.iReservationRepo.AddReservation(reservation);

            return Ok();
        }

        public IActionResult EditReservationStatus(int reservationId, string newStatus)
        {
            Reservation reservation = this.iReservationRepo.FindReservation(reservationId);
            if (reservation == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return BadRequest();
            }

            string? matchedStatus = ValidStatuses.FirstOrDefault(s => s.Equals(newStatus.Trim(), StringComparison.OrdinalIgnoreCase));
            if (matchedStatus == null || reservation.Status == matchedStatus)
            {
                return BadRequest();
            }

            if (reservation.Status == "Cancelled" || reservation.Status == "Checked Out")
            {
                return BadRequest();
            }

            reservation.Status = matchedStatus;
            this.iReservationRepo.EditReservation(reservation);

            return Ok();
        }
    }
}