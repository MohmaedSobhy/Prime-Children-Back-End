using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Common.Language;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Teachers.Response
{
    public class TeacherDTO : PersonDTO
    {

        public static TeacherDTO MapFromEntity(Person entity, string lang)
        {
            return new TeacherDTO
            {
                Id = entity.Id.ToString(),
                phoneNumber = entity.PhoneNumber!,
                FullName = LanguageCode.IsArabic(lang) ? entity.NameAr : entity.NameEn,
                Address = LanguageCode.IsArabic(lang) ? entity.AddressAR : entity.AddressEN
            };
        }
    }
}
