namespace DomainLayer.Entities.Student
{
    public class Attendance:BaseEntity<int>
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int GroupId { get; set; }
        public Group Group { get; set; }

        public DateTime Date { get; set; }
        public string Status { get; set; } // Present / Absent / Late

        public int? RecordedByTeacherId { get; set; }
        public Teacher RecordedByTeacher { get; set; }
    }
}
