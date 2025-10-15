namespace DomainLayer.Entities.Student
{
    public class Parent:BaseEntity<int>
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Occupation { get; set; }
        public string NationalId { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Student> Children { get; set; }
    }
}
