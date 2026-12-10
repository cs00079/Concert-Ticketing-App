using MIST452FinalClassLibrarySeets;

namespace MIST452FinalMVCSeets.Models
{
    public interface IAddressRepo
    {
        public Address FindAddress(int addressID);
    }
}