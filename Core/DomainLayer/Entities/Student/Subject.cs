using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DomainLayer.Entities.Student
{
    public class Subject:BaseEntity<int>
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int? BranchId { get; set; }
        public Branch Branch { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<TeacherSubject> TeacherSubjects { get; set; }
        public ICollection<StudentSubject> StudentSubjects { get; set; }
        public ICollection<Exam> Exams { get; set; }
        public ICollection<Group> Groups { get; set; }
    }
}
