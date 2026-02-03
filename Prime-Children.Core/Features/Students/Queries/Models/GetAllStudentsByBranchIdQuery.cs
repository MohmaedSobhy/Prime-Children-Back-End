using MediatR;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;

namespace Prime_Children.Core.Features.Students.Queries.Models
{
    public class GetAllStudentsByBranchIdQuery : IRequest<Response<List<StudentResponse>>>
    {
        public int BranchId { get; set; }
        public string lang { get; set; }

        public GetAllStudentsByBranchIdQuery(int branchId, string lang)
        {
            BranchId = branchId;
            this.lang = lang;
        }
    }
}
