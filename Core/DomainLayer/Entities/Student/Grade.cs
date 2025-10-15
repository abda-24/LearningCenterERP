using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities.Student
{
    public class Grade:BaseEntity<int>
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; }

        public double Score { get; set; }
        public double MaxScore { get; set; }
        public DateTime DateRecorded { get; set; }
    }
}
