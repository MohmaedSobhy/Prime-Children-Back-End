using Prime_Children_Data.Entity;

namespace Prime_Children.Data.Entity
{
    public class Attendance
    {
        public int Id { get; set; }
        public int? StudentId { get; set; }
        public Student? Student { get; set; }

        public string? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }

        public DateOnly Date { get; set; }

        public AttendanceStatus Status { get; set; }

        public AttendanceFor AttendanceFor { get; set; }
    }
}
