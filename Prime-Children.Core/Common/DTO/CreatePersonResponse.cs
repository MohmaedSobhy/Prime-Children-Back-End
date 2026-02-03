using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prime_Children.Core.Common.DTO
{
    public class CreatePersonResponse
    {
        public string Id { get; set; }
      
        public string FullNameAr { get; set; }

        
        public string FullNameEN { get; set; }

        public string AddressAr { get; set; }

      
        public string AddressEn { get; set; }

       
        public string PhoneNumber { get; set; }

    }
}
