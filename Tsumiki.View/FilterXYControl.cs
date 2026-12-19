namespace Tsumiki.View;

internal class FilterXYControl : XYControl
{
    private readonly RectF _backgroundRect;

    public FilterXYControl(
        AudioModel model,
        AudioParameter cutoff,
        AudioParameter resonance,
        RectF control,
        RectF texture)
        : base(model, cutoff, resonance, control, texture)
    {
        var textureSize = TextureToControl(texture.Size);
        var motionSize = control.Size - textureSize;
        var origin = textureSize * 0.5f;
        _backgroundRect = new RectF(
            origin.Width,
            origin.Height,
            origin.Width + motionSize.Width,
            origin.Height + motionSize.Height);
    }

    internal override void RenderCore(IDrawingContext context)
    {
        context.DrawFilterGraph(_backgroundRect + GlobalRect.Location, (float)XData.NormalizedValue, (float)YData.PlainValue);
        base.RenderCore(context);
    }
}
