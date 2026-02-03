using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prime_Children.Data.Entity
{
    public class Activity
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string NameAR { get; set; }=string.Empty;
        [Required]
        [MaxLength(50)]
        public string NameEn { get; set; }=string.Empty;
 
      //  public string imageUrl { get; set; }=string.Empty;
    }
}
