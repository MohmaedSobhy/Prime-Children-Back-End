using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Data.Entity
{
    public class Room
    {
        public int Id { get; set; }

        public string NameAr { get; set; } = string.Empty;

        public string NameEn { get; set; } = string.Empty;

        public List<Student> Students { get; set; } =new List<Student>();

        public int BranchNurseryId { get; set; }
        public BranchNursery Branch { get; set; }
    }
}
