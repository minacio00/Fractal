namespace Fractal.Application.Rendering;

public class RenderedImage
{
  public int Width { get; }
  public int Height { get; }
  public Rgba32[] Pixels { get; }

  public RenderedImage(int width, int height)
  {
    Width = width;
    Height = height;
    Pixels = new Rgba32[Width * Height];
  }

  public Rgba32 this[int x, int y]
  {
    get => Pixels[y * Width + x];
    set => Pixels[y * Width + x] = value;
  }

}


public readonly struct Rgba32
{
  public readonly byte R; // Red
  public readonly byte G; // Green
  public readonly byte B; // Blue
  public readonly byte A; // Alpha (Transparency)

  public Rgba32(byte r, byte g, byte b, byte a = 255)
  {
    R = r;
    G = g;
    B = b;
    A = a;
  }
}
