using MediatR;
using Microsoft.AspNetCore.Http;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prime_Children.Core.Features.Main_Nursery.Commands.Models
{
    public class CreateNurseryCommand : IRequest<Response<NurseryDTO>>
    {
        [Required]
        public string NurseryNameAr { get; set; }
        [Required]
        public string NurseryNameEn { get; set; }

        [Required]
        public string HeadManagerId { get; set; }

        //[Required]
        //public IFormFile imageFile { get; set; }

    }
}
