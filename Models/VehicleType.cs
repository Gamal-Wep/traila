using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrailA.Models
{
    public class VehicleType
    {
        [Key]
        public int VehicleTypeId { get; set; }
        [Required]
        public string Name { get; set; }
        [Range(1,int.MaxValue)]
        public int BaseFare { get; set; }

        [ForeignKey("CreatedByUserId")]
        public int CreatedByUserId { get; set; }
        public User Users { get; set; }
        public List<Ride>Rides { get; set; }

    }
}