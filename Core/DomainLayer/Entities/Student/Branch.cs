using DomainLayer.Entities.Student;
using System.Text.RegularExpressions;
using Group = System.Text.RegularExpressions.Group;

public class Branch : BaseEntity<int>
{
    public string Name { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string ManagerName { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Teacher> Teachers { get; set; }
    public ICollection<Student> Students { get; set; }
    public ICollection<Subject> Subjects { get; set; }
    public ICollection<Group> Groups { get; set; }
}
