public class Subject
{
    public int Id { get; set; }

    public string Title { get; set; }

    public int InstructorId { get; set; }
    public Instructor? Instructor { get; set; }

    public List<Enrollment>? Enrollments { get; set; }
}