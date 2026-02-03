using Microsoft.EntityFrameworkCore;
using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Prime_Children_Data.Entity
{
    public class Student
    {

        [Required]
        public int Id { get; set; }

        [MaxLength(35)]
        [Required]
        public string NameAR { get; set; }=string.Empty;

        [MaxLength(35)]
        [Required]
        public string NameEn { get; set; }=string.Empty;

        [Required]
        [Range(3, 7)]
        public int Age { get; set; }

        [Required]
        public string ParentId { get; set; }=string.Empty;
        [ForeignKey("ParentId")]
        public Parent parent { get; set; }=default!;

        [Required]
        public int BranchNurseryId { get; set; }
        [ForeignKey("BranchNurseryId")]
        public BranchNursery BranchNursery { get; set; }=default!;

        public int? RoomId { get; set; }

        public Room? Room { get; set; }

        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
        public  List<Nap> Naps { get; set; } = new List<Nap>();
        public List<BathRoom> BathRoomLogs { get; set; } = new List<BathRoom>();

    }
}
