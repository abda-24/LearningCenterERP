using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities.Student
{
    public class Room:BaseEntity<int>
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string Location { get; set; }
        public bool IsAvailable { get; set; } = true;

        public ICollection<Group> Groups { get; set; }
    }
}
