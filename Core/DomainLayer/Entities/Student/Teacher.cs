using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DomainLayer.Entities.Student
{
    public class Teacher:BaseEntity<int>
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public string Specialization { get; set; }
        public int ExperienceYears { get; set; }
        public string Status { get; set; }  // Active, Inactive
        public string PhotoUrl { get; set; }
        public string Notes { get; set; }

        // 🔗 Relationships
        public int? BranchId { get; set; }
        public Branch Branch { get; set; }

        public ICollection<Group> Groups { get; set; }
        public ICollection<TeacherSubject> TeacherSubjects { get; set; }
        public ICollection<Attendance> RecordedAttendances { get; set; }
    }
}
