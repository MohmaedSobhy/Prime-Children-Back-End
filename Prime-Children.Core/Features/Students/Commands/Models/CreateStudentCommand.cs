using MediatR;
using Prime_Children.Core.Response;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Prime_Children.Core.Features.Students.Commands.Models
{
    public class CreateStudentCommand : IRequest<Response<CreateStudentCommand>>
    {
        [MaxLength(35)]
        [Required]
        public string NameAR { get; set; } = string.Empty;

        [MaxLength(35)]
        [Required]
        public string NameEn { get; set; } = string.Empty;

        [Required]
        [Range(3, 7)]
        public int Age { get; set; }

        [Required]
        public string ParentId { get; set; } = string.Empty;

        [Required]
        public int BranchId { get; set; }

    }
}
