namespace Tsumiki.View;

internal class ModulationVerticalSlider(AudioParameter data, RectF control, RectF backgroundTexture, RectF texture, bool isHitAllArea = true, double yDragFactor = -4.0)
    : VerticalSlider(data, control, texture, isHitAllArea, yDragFactor)
{
    internal override void RenderCore(IDrawingContext context)
    {
        if (Data.PlainValue == 0.0) return;

        context.DrawImage(in GlobalRect, in backgroundTexture);
        base.RenderCore(context);
    }
}
