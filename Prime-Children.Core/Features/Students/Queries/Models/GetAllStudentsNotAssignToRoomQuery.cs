using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Prime_Children_Data.Entity;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;

namespace Prime_Children.Core.Features.Students.Queries.Models
{
    public class GetAllStudentsNotAssignToRoomQuery:IRequest<Response<List<StudentResponse>>>
    {
        public int branchId { get; set; }
        public string lang { get; set; }
        public GetAllStudentsNotAssignToRoomQuery(int branchId, string lang)
        {
            this.branchId = branchId;
            this.lang = lang;
        }
    }
}
