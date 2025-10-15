using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DomainLayer.Entities.Student
{
    public class Exam:BaseEntity<int>
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public double MaxScore { get; set; }
        public string Type { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public int? GroupId { get; set; }
        public Group Group { get; set; }

        public ICollection<Grade> Grades { get; set; }
    }
}
