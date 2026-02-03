using Prime_Children.Core.Common.Language;
using Prime_Children.Core.Features.Managers.Queries.Response;
using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Features.NurseryBranch.Response
{
  public   class BranchNurseryDTO
    {

        public string address { get; set; }

        public ManagerDTO manager { get; set; }

        public string name { get; set; }



        public static BranchNurseryDTO FromEntity(BranchNursery branchNursery,string lang)
        {
            return new BranchNurseryDTO
            {
                name = LanguageCode.IsArabic(lang) ? branchNursery.Nursery.TitleAR : branchNursery.Nursery.TitleEN,
                address = LanguageCode.IsArabic(lang)?branchNursery.AddressAR:branchNursery.AddressEn,
            //    manager = ManagerDTO.MapFromEntity(branchNursery.BranchManager,lang),

            };
        }

    }
}
