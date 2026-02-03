using MediatR;
using Prime_Children.Core.Features.Students.Queries.Response;
using Prime_Children.Core.Response;


namespace Prime_Children.Core.Features.Students.Queries.Models
{
    public class GetAllStudentsByMainNurseryQuery : IRequest<Response<List<StudentResponse>>>
    {
        public int MainNurseryId { get; set; }
        public string lang { get; set; }

        public GetAllStudentsByMainNurseryQuery(int mainNurseryId, string lang)
        {
            MainNurseryId = mainNurseryId;
            this.lang = lang;
        }
    }    
}
