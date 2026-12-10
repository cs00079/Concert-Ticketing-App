using MIST452FinalClassLibrarySeets;

namespace MIST452FinalMVCSeets.Models
{
    public interface IRecipientRepo
    {
        public Recipient FindRecipient(int recipientID);
    }
}