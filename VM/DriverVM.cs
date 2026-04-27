using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using TrailA.Models;

namespace TrailA.VM
{
    public class DriverVM
    {
        public int DriverId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [SpecialName]
        public string LiceneNumber { get; set; }
        [Required]
        [MinLength(11)]
        [MaxLength(11)]
        public string Phone { get; set; }
        public string Status { get; set; }
        [ForeignKey("CreatedByUserId")]
        public int CreatedByUserId { get; set; }
    
        public List<User> Users { get; set; }=new List<User>();

    }
}
