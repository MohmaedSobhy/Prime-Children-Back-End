using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prime_Children.Core.Features.Employees.Queries.Models;
using Prime_Children.Core.Features.Head_Manager.Commands.Models;
using Prime_Children.Core.Features.UserDataEntry.Commands.Models;
using Prime_Children.Core.Response;
using Prime_Children.Data.Entity;

namespace Prime_Children_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : ControllerBase
    {

        private readonly IMediator _mediaotor;
       public EmployeeController(IMediator mediator)
        {
            _mediaotor = mediator;
        }

        [HttpGet("{language:alpha}")]
        public async Task<IActionResult> GetAllEmployee(string language)
        {
            var result = await _mediaotor.Send(new GetListOfEmployeeQuery(language) );
            return this.ToActionResult(result); ;
        }

        [HttpPost()]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeCommand employee)
        {
            var result = await _mediaotor.Send(employee);
            return this.ToActionResult(result); ;
        }

        [HttpGet("{language:alpha}/{id}")]
        public async Task<IActionResult> GetEmployeeById(string language,string id)
        {
            var result = await _mediaotor.Send(new GetEmployeeByIdQuery(language:language,id:id));
            return this.ToActionResult(result); ;
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mediaotor.Send(new DeleteEmployeeCommand(id));
            return this.ToActionResult(result); ;
        }


    }
}
