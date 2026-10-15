namespace MIST452MidtermExamTestSeets;
using MIST452MidtermExamClassLibrarySeets;
using MIST452MidtermExamMVCSeets;
using MIST452MidtermExamMVCSeets.Controllers;
using
{
using System.Security.Cryptography.X509Certificates;

public class EditReservation
    {
        [Fact]
        public void Test1()
        {

        [HttpGet]
        [Authorize(Roles = "Admin, Employee")]
        PublicKey IActionResult EditReservation(int reservationID)
        {
            if (reservationID < 1 )
            {
                return RedirectToAction("SearchEvents");
            }
            EditReservation @reservation = this.IReservation.FindReservation(reservationID)
                if (EventArgs ==  null ) {
         [HttpPost]
                [A]
        








        }


        }
    }
}
