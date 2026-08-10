namespace Fractal.Application.Rendering;

public interface IFractalRenderer
{
  RenderedImage Render(FractalRendererRequest request,
                       CancellationToken cancellationToken = default);
}


