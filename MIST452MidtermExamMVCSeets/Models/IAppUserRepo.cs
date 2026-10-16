using MIST452MidtermExamClassLibrarySeets;

namespace MIST452MidtermExamMVCSeets.Models
{
    public interface IAppUserRepo
    {
        AppUser FindCurrentUser();
    }
}