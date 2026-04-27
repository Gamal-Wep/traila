using System.ComponentModel.DataAnnotations;

namespace TrailA.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [Range(9,int.MaxValue)]
        public string Password { get; set; }
        [Required]
        [StringLength(11)]
        public string Phone { get; set; }
        public string Role { get; set; }
        public List<Driver> Drivers { get; set; } 
        public List<VehicleType> VehicleTypes { get; set; }
        
        public List<Ride> Rides{ get; set; }


    }
}
