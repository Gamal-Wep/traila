using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrailA.Models
{
    public class Ride
    {
        [Key]
        public int RideId { get; set; }
        [Required]
        public string PickupLocation { get; set; }
        public string DropofLocation { get; set; }
        
        [Required]
        
        public DateTime RideDateTime { get; set; }
        [Range(1,int.MaxValue)]
        public int Fare { get; set; }
       
        public string Stuts { get; set; }
        [ForeignKey("DriverId")]
        public int DriverId { get; set; }

        [ForeignKey("VehicleTypeId")]
        public int VehicleTypeId { get; set; }
        [ForeignKey("UserId")]
        public int UserId { get; set; }
        public User Users { get; set; }
        public Driver Driver { get; set; }
        public VehicleType VehicleTypes { get; set; }
    }
}
