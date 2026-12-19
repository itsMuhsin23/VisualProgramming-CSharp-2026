namespace StudentRegister;

/// <summary>
/// Signature for handlers notified when a mark is added to a <see cref="Student"/>.
/// </summary>
/// <param name="msg">A message describing the added mark.</param>
public delegate void MarkHandler(string msg);

/// <summary>
/// A student with a validated mark (0-100).
/// </summary>
public class Student : Person
{
    private int _mark;

    /// <summary>
    /// Initializes a new <see cref="Student"/>, calling the <see cref="Person"/> constructor.
    /// </summary>
    /// <param name="name">The student's name.</param>
    /// <param name="id">The student's identifier.</param>
    /// <param name="course">The course the student is enrolled in.</param>
    public Student(string name, int id, CourseCode course) : base(name, id)
    {
        Course = course;
    }

    /// <summary>The course this student is enrolled in.</summary>
    public CourseCode Course { get; }

    /// <summary>Raised exactly once each time a valid mark is set.</summary>
    public event MarkHandler? OnMarkAdded;

    /// <summary>
    /// Gets or sets the student's mark. The setter validates the value.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0-100.</exception>
    public int Mark
    {
        get => _mark;
        set
        {
            if (value < 0 || value > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Mark must be between 0 and 100.");
            }

            _mark = value;
            OnMarkAdded?.Invoke($"{name} received a mark of {value}");
        }
    }

    /// <summary>Prints the student's name, course and mark.</summary>
    public override void Describe()
    {
        Console.WriteLine($"Student {name} (ID {id}) - {Course} - Mark: {Mark}");
    }
}
