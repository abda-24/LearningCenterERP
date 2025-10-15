using System.Diagnostics;
using System.Text.RegularExpressions;

namespace DomainLayer.Entities.Student
{
    public class Student:BaseEntity<int>
    {
        public string FullName { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; }  // Active, Inactive, Graduated
        public string PhotoUrl { get; set; }
        public string Notes { get; set; }

        //  Relationships
        public int? GuardianId { get; set; }
        public Parent Guardian { get; set; }

        public int? GroupId { get; set; }
        public Group Group { get; set; }

        public int? BranchId { get; set; }
        public Branch Branch { get; set; }

        // One-to-Many
        public ICollection<Grade> Grades { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
        public ICollection<Payment> Payments { get; set; }
        public ICollection<Reward> Rewards { get; set; }

        // Many-to-Many
        public ICollection<StudentSubject> StudentSubjects { get; set; }
    }
}
