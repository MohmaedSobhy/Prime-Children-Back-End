using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prime_Children.Core.Common.DTO
{
    public class CreatePersonCommand
    {
        [Required]
        [MaxLength(120)]
        public string FullNameAr { get; set; }

        [Required]
        [MaxLength(120)]
        public string FullNameEN { get; set; }

        [Required]
        [MaxLength(120)]
        public string AddressAr { get; set; }

        [Required]
        [MaxLength(120)]
        public string AddressEn { get; set; }

        [Required]
        [Phone]
        [MaxLength(20)]
        public string PhoneNumber { get; set; }

        [Phone]
        [MaxLength(20)]
        public string? SecondPhoneNumber { get; set; }

        [Required]
        [PasswordPropertyText]
        public string password { get; set; }
    }
}
