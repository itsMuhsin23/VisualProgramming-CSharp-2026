namespace StudentRegister;

/// <summary>
/// A course identifier with its credit value (stretch goal: a value type used inside <see cref="Student"/>).
/// </summary>
/// <param name="Code">The course code, e.g. "CS101".</param>
/// <param name="Credits">The number of credits the course is worth.</param>
public readonly record struct CourseCode(string Code, int Credits)
{
    /// <summary>Returns the course as "CODE (N credits)".</summary>
    public override string ToString() => $"{Code} ({Credits} credits)";
}
