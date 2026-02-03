using Prime_Children.Core.Common.DTO;
using Prime_Children.Core.Features.NurseryBranch.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.Main_Nursery.Queries.Response
{
    public class MainNurseryDetailsDTO
    {
        public int Id { get; set; }
        public string TitleAR { get; set; }
        
        public string TitleEN { get; set; }

        public int numberOfBranches { get; set; }

        public PersonDTO HeadManager { get; set; }

        public List<BranchNurseryDTO> branches { get; set; }
        = new List<BranchNurseryDTO>();
    }
}
