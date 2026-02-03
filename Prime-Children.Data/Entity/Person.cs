using Microsoft.AspNetCore.Identity;
using Prime_Children.Data.Entity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prime_Children_Data.Entity
{
    public  class Person : IdentityUser
    {
      

        [Required]
        [MaxLength(75)]
        public string NameAr { get; set; } = string.Empty;
        [MaxLength(75)]
        public string NameEn { get; set; } =string.Empty;

        [Required]
        [StringLength(150)]
        public string AddressAR { get; set; } =string.Empty;

        [Required]
        [StringLength(150)]
        public string AddressEN { get; set; } = string.Empty;

        public int? BranchNurseryId { get; set; }
        public BranchNursery? Branch { get; set; } = default!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Phone]
        [MaxLength(20)]
        public string? AdditionalPhoneNumber { get; set; }

        public ICollection<Note> Notes { get; set; }
            = new List<Note>();

    }
}
