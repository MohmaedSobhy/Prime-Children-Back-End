using Prime_Children.Core.Common.DTO;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Parents.Queries.Response
{
    public class ParentDto : PersonDTO
    {
        public int branchId { get; set; }

        public ParentDto() { }
        

        public static ParentDto MapFromEntity(Person person,string lang)
        {
            var personDto = PersonDTO.MapFromEntity(person, lang);

            return new ParentDto
            {
                Id = personDto.Id,
                FullName = personDto.FullName,
                phoneNumber = personDto.phoneNumber,
                Address = personDto.Address,
                branchId = person.BranchNurseryId??0,
            };
        }
    }
}
