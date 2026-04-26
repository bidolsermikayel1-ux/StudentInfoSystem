public class Instructor
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public List<Subject>? Subjects { get; set; }
}