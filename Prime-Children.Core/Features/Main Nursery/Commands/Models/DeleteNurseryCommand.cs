using MediatR;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Main_Nursery.Commands.Models
{
    public class DeleteNurseryCommand : IRequest<Response<NurseryDTO>>
    {
        public int Id;

        public DeleteNurseryCommand(int id)
        {
            Id = id;
        }
    }
}
