using MediatR;
using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Response;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Prime_Children.Core.Features.Head_Manager.Commands.Models
{
    public class CreateHeadManagerCommand : CreatePersonCommand, IRequest<Response<CreatePersonResponse>>
    {
       

    }
}
