using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities.Student
{
    public class Payment : BaseEntity<int>
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        public string Method { get; set; } // Cash / Card / Online
        public string Description { get; set; }
    }
}
