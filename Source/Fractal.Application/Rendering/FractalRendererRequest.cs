namespace Fractal.Application.Rendering;

public sealed record FractalRendererRequest(
    int Width,
    int Height,
    int MaxIterations,
    double CenterX,
    double CenterY,
    double Scale
);

