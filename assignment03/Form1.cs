namespace BouncingBall;

/// <summary>Window with a ball that bounces inside the drawing area.</summary>
public partial class Form1 : Form
{
    private const int BallSize = 50;

    private int _x = 50;
    private int _y = 50;
    private int _dirX = 1;   // +1 = moving right, -1 = moving left
    private int _dirY = 1;   // +1 = moving down,  -1 = moving up
    private int _speed;      // pixels per tick

    /// <summary>Creates the form and sets the initial speed.</summary>
    public Form1()
    {
        InitializeComponent();
        _speed = trackSpeed.Value;
    }

    private void btnStart_Click(object? sender, EventArgs e)
    {
        animationTimer.Start();
        btnStart.Enabled = false;
        btnStop.Enabled = true;
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        animationTimer.Stop();
        btnStart.Enabled = true;
        btnStop.Enabled = false;
    }

    private void trackSpeed_ValueChanged(object? sender, EventArgs e)
    {
        _speed = trackSpeed.Value;
        lblSpeedValue.Text = _speed.ToString();
    }

    /// <summary>Moves the ball one step and bounces it off the edges.</summary>
    private void animationTimer_Tick(object? sender, EventArgs e)
    {
        _x += _dirX * _speed;
        _y += _dirY * _speed;

        int maxX = canvas.ClientSize.Width - BallSize;
        int maxY = canvas.ClientSize.Height - BallSize;

        if (_x <= 0)
        {
            _x = 0;
            _dirX = 1;
        }
        else if (_x >= maxX)
        {
            _x = Math.Max(0, maxX);
            _dirX = -1;
        }

        if (_y <= 0)
        {
            _y = 0;
            _dirY = 1;
        }
        else if (_y >= maxY)
        {
            _y = Math.Max(0, maxY);
            _dirY = -1;
        }

        canvas.Invalidate();
    }

    /// <summary>Keeps the ball inside the area when the window is shrunk.</summary>
    private void canvas_Resize(object? sender, EventArgs e)
    {
        _x = Math.Clamp(_x, 0, Math.Max(0, canvas.ClientSize.Width - BallSize));
        _y = Math.Clamp(_y, 0, Math.Max(0, canvas.ClientSize.Height - BallSize));
    }

    private void canvas_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.FillEllipse(Brushes.Crimson, _x, _y, BallSize, BallSize);
    }
}
