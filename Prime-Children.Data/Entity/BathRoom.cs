using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Data.Entity
{
    public enum ToiletingType
    {
        Nappy = 1,
        Potty = 2,
        Toilet = 3
    }
    public class BathRoom
    {

        public int Id { get; set; }

        public ToiletingType Type { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int NappyCounter { get; set; }

        public int NappyPottyCounter { get; set; }

        public int ToliletCounter { get; set; }

        public int DiaperCounter { get; set; }
        public int StudentId { get; set; }
        public  Student Student { get; set; } = default!;

    }
}
