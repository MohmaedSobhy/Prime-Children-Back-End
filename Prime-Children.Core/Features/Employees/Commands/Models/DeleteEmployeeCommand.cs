using MediatR;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.UserDataEntry.Commands.Models
{
    public class DeleteEmployeeCommand : IRequest<Response<DeleteEmployeeCommand>>
    {
        public string UserDataEntryId { get; set; } = string.Empty;
       public  DeleteEmployeeCommand(string Id)
        {
            UserDataEntryId = Id;
        }
    }
}
