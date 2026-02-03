using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Prime_Children_Data.Entity;
namespace Prime_Children.Data.Entity
{
    public class BranchNursery
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)] 
        public string AddressAR { get; set; } = string.Empty;
        [Required]
        [MaxLength(255)]
        public string AddressEn { get; set; } = string.Empty;

        [Required]
        public string ManagerId { get; set; } = string.Empty;
        public Manager BranchManager { get; set; } = default!;

        public int MainNurseryId { get; set; }
        
        public virtual MainNursery Nursery { get; set; } = default!;

       public ICollection<Person> Members { get; set; } = new List<Person>();
       public ICollection<Student> Students { get; set; } = new List<Student>();
       public ICollection<Room> Rooms { get; set; } = new List<Room>();

    }
}
