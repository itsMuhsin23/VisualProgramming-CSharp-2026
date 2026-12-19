namespace StudentRegister;

/// <summary>
/// Base class for any person in the register. Cannot be instantiated directly.
/// </summary>
public abstract class Person
{
    /// <summary>The person's name. Only the class itself and derived classes can read it.</summary>
    protected string name;

    /// <summary>A field accessible only to <see cref="Person"/> and its subclasses.</summary>
    protected int id;

    /// <summary>
    /// Initializes a new <see cref="Person"/>.
    /// </summary>
    /// <param name="name">The person's name.</param>
    /// <param name="id">The person's identifier.</param>
    protected Person(string name, int id)
    {
        this.name = name;
        this.id = id;
    }

    /// <summary>Gets the person's name.</summary>
    public string Name => name;

    /// <summary>
    /// Prints a description of this person. Each subclass must provide its own version.
    /// </summary>
    public abstract void Describe();
}
