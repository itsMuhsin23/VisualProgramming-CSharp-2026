namespace SimpleCalculator;

/// <summary>The calculator window.</summary>
public partial class Form1 : Form
{
    /// <summary>Creates the form and its controls.</summary>
    public Form1()
    {
        InitializeComponent();
    }

    private void btnAdd_Click(object? sender, EventArgs e) => Compute(Operation.Add);

    private void btnSubtract_Click(object? sender, EventArgs e) => Compute(Operation.Subtract);

    private void btnMultiply_Click(object? sender, EventArgs e) => Compute(Operation.Multiply);

    private void btnDivide_Click(object? sender, EventArgs e) => Compute(Operation.Divide);

    /// <summary>Validates both inputs, runs the operation and shows the result or an error.</summary>
    private void Compute(Operation op)
    {
        if (!double.TryParse(txtFirst.Text, out double a))
        {
            ShowError("Enter a valid first number.", txtFirst);
            return;
        }

        if (!double.TryParse(txtSecond.Text, out double b))
        {
            ShowError("Enter a valid second number.", txtSecond);
            return;
        }

        try
        {
            txtResult.Text = Calculator.Calculate(a, b, op).ToString();
        }
        catch (DivideByZeroException)
        {
            ShowError("Cannot divide by zero.", txtSecond);
        }
    }

    private void ShowError(string message, TextBox toFocus)
    {
        txtResult.Clear();
        MessageBox.Show(message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        toFocus.Focus();
        toFocus.SelectAll();
    }
}
