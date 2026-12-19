namespace SimpleCalculator;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblFirst = new Label();
        txtFirst = new TextBox();
        lblSecond = new Label();
        txtSecond = new TextBox();
        btnAdd = new Button();
        btnSubtract = new Button();
        btnMultiply = new Button();
        btnDivide = new Button();
        lblResult = new Label();
        txtResult = new TextBox();
        SuspendLayout();
        //
        // lblFirst
        //
        lblFirst.AutoSize = true;
        lblFirst.Location = new Point(20, 27);
        lblFirst.Name = "lblFirst";
        lblFirst.Text = "First Number:";
        //
        // txtFirst
        //
        txtFirst.Location = new Point(140, 24);
        txtFirst.Name = "txtFirst";
        txtFirst.Size = new Size(240, 27);
        txtFirst.TabIndex = 0;
        //
        // lblSecond
        //
        lblSecond.AutoSize = true;
        lblSecond.Location = new Point(20, 77);
        lblSecond.Name = "lblSecond";
        lblSecond.Text = "Second Number:";
        //
        // txtSecond
        //
        txtSecond.Location = new Point(140, 74);
        txtSecond.Name = "txtSecond";
        txtSecond.Size = new Size(240, 27);
        txtSecond.TabIndex = 1;
        //
        // btnAdd
        //
        btnAdd.Location = new Point(20, 125);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(80, 40);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "+";
        btnAdd.Click += btnAdd_Click;
        //
        // btnSubtract
        //
        btnSubtract.Location = new Point(110, 125);
        btnSubtract.Name = "btnSubtract";
        btnSubtract.Size = new Size(80, 40);
        btnSubtract.TabIndex = 3;
        btnSubtract.Text = "−";
        btnSubtract.Click += btnSubtract_Click;
        //
        // btnMultiply
        //
        btnMultiply.Location = new Point(200, 125);
        btnMultiply.Name = "btnMultiply";
        btnMultiply.Size = new Size(80, 40);
        btnMultiply.TabIndex = 4;
        btnMultiply.Text = "×";
        btnMultiply.Click += btnMultiply_Click;
        //
        // btnDivide
        //
        btnDivide.Location = new Point(290, 125);
        btnDivide.Name = "btnDivide";
        btnDivide.Size = new Size(80, 40);
        btnDivide.TabIndex = 5;
        btnDivide.Text = "÷";
        btnDivide.Click += btnDivide_Click;
        //
        // lblResult
        //
        lblResult.AutoSize = true;
        lblResult.Location = new Point(20, 190);
        lblResult.Name = "lblResult";
        lblResult.Text = "Result:";
        //
        // txtResult
        //
        txtResult.Location = new Point(140, 187);
        txtResult.Name = "txtResult";
        txtResult.ReadOnly = true;
        txtResult.Size = new Size(240, 27);
        txtResult.TabStop = false;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 240);
        Controls.Add(lblFirst);
        Controls.Add(txtFirst);
        Controls.Add(lblSecond);
        Controls.Add(txtSecond);
        Controls.Add(btnAdd);
        Controls.Add(btnSubtract);
        Controls.Add(btnMultiply);
        Controls.Add(btnDivide);
        Controls.Add(lblResult);
        Controls.Add(txtResult);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Simple Calculator";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblFirst;
    private TextBox txtFirst;
    private Label lblSecond;
    private TextBox txtSecond;
    private Button btnAdd;
    private Button btnSubtract;
    private Button btnMultiply;
    private Button btnDivide;
    private Label lblResult;
    private TextBox txtResult;
}
