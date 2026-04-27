using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrailA.Models;

namespace TrailA.VM
{
    public class VehicleTypeVM
    {
        public int VehicleTypeId { get; set; }
        [Required]
        public string Name { get; set; }
        [Range(1, int.MaxValue)]
        public int BaseFare { get; set; }

        public int CreatedByUserId { get; set; }
        public List<User> Users { get; set; } = new();
    
    }
}
