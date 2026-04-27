using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrailA.Models;

namespace TrailA.VM
{
    public class RideVM
    {
        
        public int RideId { get; set; }
        [Required]
        public string PickupLocation { get; set; }
        public string DropofLocation { get; set; }

        [Required]

        public DateTime RideDateTime { get; set; }
        [Range(1, int.MaxValue)]
        public int Fare { get; set; }

        public string Stuts { get; set; }
        public int DriverId { get; set; }
        public int UserId { get; set; } 
        public int VehicleTypeId { get; set; }

        public List<User> Users { get; set; } = new();
        public List<Driver> Drivers { get; set; } = new();
        public List<VehicleType> VehicleTypes {  get; set; } = new();   
    }
}
