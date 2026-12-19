namespace SimpleCalculator;

/// <summary>The four arithmetic operations the calculator supports.</summary>
public enum Operation
{
    /// <summary>a + b</summary>
    Add,
    /// <summary>a - b</summary>
    Subtract,
    /// <summary>a × b</summary>
    Multiply,
    /// <summary>a ÷ b</summary>
    Divide
}

/// <summary>Pure calculation logic, kept separate from the form so it can be reused.</summary>
public static class Calculator
{
    /// <summary>Applies <paramref name="op"/> to two numbers.</summary>
    /// <param name="a">The first number.</param>
    /// <param name="b">The second number.</param>
    /// <param name="op">The operation to perform.</param>
    /// <returns>The result of the operation.</returns>
    /// <exception cref="DivideByZeroException">Dividing by zero.</exception>
    public static double Calculate(double a, double b, Operation op) => op switch
    {
        Operation.Add => a + b,
        Operation.Subtract => a - b,
        Operation.Multiply => a * b,
        Operation.Divide => b == 0 ? throw new DivideByZeroException() : a / b,
        _ => throw new ArgumentOutOfRangeException(nameof(op))
    };
}
