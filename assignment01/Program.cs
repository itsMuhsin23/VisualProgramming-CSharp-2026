using StudentRegister;

/// <summary>Entry point of the Student Register demo.</summary>
internal static class Program
{
    /// <summary>Creates two students, subscribes to their events, adds marks and prints them.</summary>
    private static void Main()
    {
        var alice = new Student("Alice", 1, new CourseCode("CS101", 6));
        var bob = new Student("Bob", 2, new CourseCode("CS102", 4));

        alice.OnMarkAdded += msg => Console.WriteLine($"[event] {msg}");
        bob.OnMarkAdded += msg => Console.WriteLine($"[event] {msg}");

        alice.Mark = 85;
        bob.Mark = 72;

        try
        {
            bob.Mark = 150; // invalid: rejected, no event fired
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"[error] {ex.Message}");
        }

        Console.WriteLine();
        alice.Describe();
        bob.Describe();
    }
}
