using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Prime_Children_Data.Entity
{
   public class Parent : Person
    {

        public ICollection<Student> students { get; set; } = new List<Student>();

    }
}
