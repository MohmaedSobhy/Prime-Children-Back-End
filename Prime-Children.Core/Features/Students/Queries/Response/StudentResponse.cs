using Prime_Children.Core.Common.Language;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Students.Queries.Response
{
    public class StudentResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public int BranchId { get; set; }

        public static StudentResponse Create(Student student,string lang)
        {
            return new StudentResponse
            {
                Id = student.Id,
                FullName = LanguageCode.IsArabic(lang) ? student.NameAR : student.NameEn,
                Age = student.Age,
                BranchId = student.BranchNurseryId,
            };
        }
    }
}
