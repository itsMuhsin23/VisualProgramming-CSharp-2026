namespace BouncingBall;

/// <summary>A panel with double buffering turned on, so animation does not flicker.</summary>
public class DoubleBufferedPanel : Panel
{
    /// <summary>Creates the panel with double buffering enabled.</summary>
    public DoubleBufferedPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }
}
