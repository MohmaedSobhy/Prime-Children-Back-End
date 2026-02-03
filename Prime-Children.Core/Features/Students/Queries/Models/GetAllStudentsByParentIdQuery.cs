using MediatR;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;


namespace Prime_Children.Core.Features.Students.Queries.Models
{
    public class GetAllStudentsByParentIdQuery : IRequest<Response<List<StudentResponse>>>
    {
        public string ParentId { get; set; }
        public string lang { get; set; }
        public GetAllStudentsByParentIdQuery(string parentId, string lang)
        {
            ParentId = parentId;
            this.lang = lang;
        }
    }
}
