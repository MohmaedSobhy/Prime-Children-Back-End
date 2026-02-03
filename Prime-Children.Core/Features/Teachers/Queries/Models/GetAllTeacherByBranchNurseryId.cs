using MediatR;
using Prime_Children.Core.Features.Teachers.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Teachers.Queries.Models
{
    public class GetAllTeacherByBranchNurseryId : IRequest<Response<List<TeacherDTO>>>
    {
        public int BranchNurseryId { get; set; }

        public string Language { get; set; }

        public GetAllTeacherByBranchNurseryId(int branchNurseryId, string language)
        {
            this.BranchNurseryId = branchNurseryId;
            Language = language;
        }
    }
}
