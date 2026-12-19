namespace BouncingBall;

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
        components = new System.ComponentModel.Container();
        animationTimer = new System.Windows.Forms.Timer(components);
        controlPanel = new Panel();
        btnStart = new Button();
        btnStop = new Button();
        lblSpeed = new Label();
        trackSpeed = new TrackBar();
        lblSpeedValue = new Label();
        canvas = new DoubleBufferedPanel();
        controlPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trackSpeed).BeginInit();
        SuspendLayout();
        //
        // animationTimer
        //
        animationTimer.Interval = 16;
        animationTimer.Tick += animationTimer_Tick;
        //
        // controlPanel
        //
        controlPanel.BackColor = SystemColors.Control;
        controlPanel.Controls.Add(btnStart);
        controlPanel.Controls.Add(btnStop);
        controlPanel.Controls.Add(lblSpeed);
        controlPanel.Controls.Add(trackSpeed);
        controlPanel.Controls.Add(lblSpeedValue);
        controlPanel.Dock = DockStyle.Top;
        controlPanel.Name = "controlPanel";
        controlPanel.Size = new Size(700, 60);
        //
        // btnStart
        //
        btnStart.Location = new Point(12, 10);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(90, 40);
        btnStart.TabIndex = 0;
        btnStart.Text = "Start";
        btnStart.Click += btnStart_Click;
        //
        // btnStop
        //
        btnStop.Enabled = false;
        btnStop.Location = new Point(110, 10);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(90, 40);
        btnStop.TabIndex = 1;
        btnStop.Text = "Stop";
        btnStop.Click += btnStop_Click;
        //
        // lblSpeed
        //
        lblSpeed.AutoSize = true;
        lblSpeed.Location = new Point(230, 20);
        lblSpeed.Name = "lblSpeed";
        lblSpeed.Text = "Speed:";
        //
        // trackSpeed
        //
        trackSpeed.Location = new Point(290, 10);
        trackSpeed.Maximum = 20;
        trackSpeed.Minimum = 1;
        trackSpeed.Name = "trackSpeed";
        trackSpeed.Size = new Size(240, 56);
        trackSpeed.TabIndex = 2;
        trackSpeed.Value = 5;
        trackSpeed.ValueChanged += trackSpeed_ValueChanged;
        //
        // lblSpeedValue
        //
        lblSpeedValue.AutoSize = true;
        lblSpeedValue.Location = new Point(540, 20);
        lblSpeedValue.Name = "lblSpeedValue";
        lblSpeedValue.Text = "5";
        //
        // canvas
        //
        canvas.BackColor = Color.White;
        canvas.Dock = DockStyle.Fill;
        canvas.Name = "canvas";
        canvas.Paint += canvas_Paint;
        canvas.Resize += canvas_Resize;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(700, 480);
        Controls.Add(canvas);
        Controls.Add(controlPanel);
        MinimumSize = new Size(400, 300);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bouncing Ball";
        controlPanel.ResumeLayout(false);
        controlPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trackSpeed).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Timer animationTimer;
    private Panel controlPanel;
    private Button btnStart;
    private Button btnStop;
    private Label lblSpeed;
    private TrackBar trackSpeed;
    private Label lblSpeedValue;
    private DoubleBufferedPanel canvas;
}
