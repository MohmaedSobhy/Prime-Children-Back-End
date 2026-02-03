using Azure.Core;
using Prime_Children.Core.Common.Language;
using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Common.DTO
{
    public class PersonDTO
    {
        public string Id { get; set; }
        public string FullName { get; set; }

        public string phoneNumber { get; set; }

        public string Address { get; set; }

        public PersonDTO(string Id, string FullName,string phoneNumber , string Address)
        {
           this.Id = Id;
            this.FullName = FullName;
            this.phoneNumber = phoneNumber;
            this.Address = Address;
        }

        public PersonDTO()
        {
        }
        public static PersonDTO MapFromEntity(Person entity, string lang)
        {
            return new PersonDTO
            {
                Id = entity.Id.ToString(),
                phoneNumber = entity.PhoneNumber!,
                FullName = LanguageCode.IsArabic(lang) ? entity.NameAr : entity.NameEn,
                Address = LanguageCode.IsArabic(lang) ? entity.AddressAR : entity.AddressEN
            };
        }


    }
}
