using Prime_Children_Data.Entity;

namespace Prime_Children.Data.Entity
{
    public class Teacher : Person
    {
        public ICollection<Attendance> Attendances { get; set; }
         = new List<Attendance>();
    }
}
