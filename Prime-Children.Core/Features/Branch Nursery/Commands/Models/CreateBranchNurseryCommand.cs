using MediatR;
using Prime_Children.Core.Features.NurseryBranch.Response;
using Prime_Children.Core.Response;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prime_Children.Core.Features.Branch_Nursery.Commands.Models
{
    public class CreateBranchNurseryCommand : IRequest<Response<BranchNurseryDTO>>
    {
        [Required]
        [MaxLength(255)]
        public string AddressAR { get; set; }
        [Required]
        [MaxLength(255)]
        public string AddressEn { get; set; }

        [Required]
        public string ManagerId { get; set; }
        public int NurseryId { get; set; }
    }
}
