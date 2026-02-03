using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using System.Text;

namespace Prime_Children.Data.Entity
{
    public class MainNursery
    {


        [Key] 
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string TitleAR { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        
        public string TitleEN { get; set; } = string.Empty;

        public string imageUrl { get; set; } = string.Empty;

        public  List<BranchNursery> Branches { get; set; } = new List<BranchNursery>();

        [Required]
        public string HeadManagerId { get; set; } = string.Empty;

        [ForeignKey("HeadManagerId")]
        public HeadManager HeadManager { get; set; } = default!;
    }
}
