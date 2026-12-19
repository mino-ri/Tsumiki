namespace Tsumiki.View;

internal class ModulatorXYControl : XYControl
{
    private readonly RectF _backgroundRect;
    private readonly ContinuousAudioParameter? _pitch;
    private readonly BoolAudioParameter? _sync;
    private readonly AudioParameter _level;

    public ModulatorXYControl(
        AudioModel model,
        AudioParameter shapeX,
        AudioParameter shapeY,
        ContinuousAudioParameter? pitch,
        BoolAudioParameter? sync,
        AudioParameter level,
        RectF control,
        RectF texture)
        : base(model, shapeX, shapeY, control, texture)
    {
        var textureSize = TextureToControl(texture.Size);
        var motionSize = control.Size - textureSize;
        var origin = textureSize * 0.5f;
        _backgroundRect = new RectF(
            origin.Width,
            origin.Height,
            origin.Width + motionSize.Width,
            origin.Height + motionSize.Height);
        _pitch = pitch;
        _sync = sync;
        _level = level;
    }

    private const float MinX = 1f / 32768f;
    private const float MaxX = 1f - MinX;

    public override void OnParameterChanged(uint parameterId)
    {
        if (parameterId != XData.ParameterId &&
            parameterId != YData.ParameterId &&
            parameterId != _level.ParameterId &&
            parameterId != _pitch?.ParameterId &&
            parameterId != _sync?.ParameterId)
            return;

        RequestRender();
    }

    internal override void RenderCore(IDrawingContext context)
    {
        if (_level.NormalizedValue > 0.0)
        {
            context.DrawModulatorGraph(_backgroundRect + GlobalRect.Location, new GraphParameters
            {
                X = Math.Clamp((float)XData.NormalizedValue, MinX, MaxX),
                Y = (float)YData.PlainValue,
                Pitch = (float)((_pitch?.Value ?? 1.0) * 2.0),
                Period = (_sync?.Value ?? false) ? 0.5f : 1f,
            });
        }

        base.RenderCore(context);
    }
}
