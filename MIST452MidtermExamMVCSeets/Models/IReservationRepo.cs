using MIST452MidtermExamClassLibrarySeets;

namespace MIST452MidtermExamMVCSeets.Models
{
    public interface IReservationRepo
    {
        void AddReservation(Reservation reservation);
        List<Reservation> GetReservationsByRoom(int roomId);
        Reservation FindReservation(int reservationId);
        void EditReservation(Reservation reservation);
    }
}
