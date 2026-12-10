using MIST452FinalClassLibrarySeets;

namespace MIST452FinalMVCSeets.Models
{
    public interface IShipmentRepo
    {
        public void AddShipment(Shipment shipment);

        public Shipment FindShipment(int shipmentID);
        public List<Shipment> GetShipments();
    }
}