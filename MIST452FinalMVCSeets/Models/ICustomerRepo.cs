using MIST452FinalClassLibrarySeets;

namespace MIST452FinalMVCSeets.Models
{
    public interface ICustomerRepo
    {
        public Customer FindCustomer(int customerID);
    }
}