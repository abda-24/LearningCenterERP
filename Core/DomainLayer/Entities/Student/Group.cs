using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities.Student
{
    public class Group:BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int? SubjectId { get; set; }
        public Subject Subject { get; set; }
        public int? TeacherId { get; set; }
        public Teacher Teacher { get; set; }
        public int? RoomId { get; set; }
        public Room Room { get; set; }
        public int? BranchId { get; set; }
        public Branch Branch { get; set; }
        public string Schedule { get; set; }

        public ICollection<Student> Students { get; set; }
        public ICollection<Exam> Exams { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
    }
}
