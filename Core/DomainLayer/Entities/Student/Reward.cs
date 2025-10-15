using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities.Student
{
    public class Reward:BaseEntity<int>
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int Points { get; set; }
        public string Reason { get; set; }
        public DateTime DateAdded { get; set; }
    }
}
