using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Data.Entity
{
    public class Note
    {
        public int Id { get; set; }

        public string Description   { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Foreign Key
        public string PersonId { get; set; }

        // Navigation Property
        public Person Person { get; set; }

    }
}
