using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MealsController : ControllerBase
    {
        private readonly IMediator _mediaotor;
       public MealsController(IMediator mediator){
            _mediaotor = mediator;
       }


        

    }
}
