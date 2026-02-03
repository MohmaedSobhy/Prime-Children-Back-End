using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Common.Language;
using Prime_Children.Core.Features.Teachers.Response;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Managers.Queries.Response
{
    public class ManagerDTO : PersonDTO
    {
        public static ManagerDTO MapFromEntity(Person entity, string lang)
        {
            return new ManagerDTO
            {
                Id = entity.Id.ToString(),
                phoneNumber = entity.PhoneNumber!,
                FullName = LanguageCode.IsArabic(lang) ? entity.NameAr : entity.NameEn,
                Address = LanguageCode.IsArabic(lang) ? entity.AddressAR : entity.AddressEN
            };
        }
    }
}
