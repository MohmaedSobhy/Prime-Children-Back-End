using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prime_Children.Core.Features.UserDataEntry.Commands.Models
{
    public class CreateEmployeeCommand : CreatePersonCommand, IRequest<Response<CreatePersonResponse>>
    {
       
    }
}
