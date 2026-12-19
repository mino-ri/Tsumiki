namespace Tsumiki.View;

internal class CarrierXYControl : XYControl
{
    private readonly RectF _backgroundRect;
    private readonly ContinuousAudioParameter _pitch;
    private readonly BoolAudioParameter _sync;
    private readonly AudioParameter _level;
    private readonly AudioParameter _fmShapeX;
    private readonly AudioParameter _fmShapeY;
    private readonly ContinuousAudioParameter _fmPitch;
    private readonly BoolAudioParameter _fmSync;
    private readonly AudioParameter _fmLevel;

    public CarrierXYControl(
        AudioModel model,
        AudioParameter shapeX,
        AudioParameter shapeY,
        ContinuousAudioParameter pitch,
        BoolAudioParameter sync,
        AudioParameter level,
        AudioParameter fmShapeX,
        AudioParameter fmShapeY,
        ContinuousAudioParameter fmPitch,
        BoolAudioParameter fmSync,
        AudioParameter fmLevel,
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
        _fmShapeX = fmShapeX;
        _fmShapeY = fmShapeY;
        _fmPitch = fmPitch;
        _fmSync = fmSync;
        _fmLevel = fmLevel;
    }

    private const float MinX = 1f / 32768f;
    private const float MaxX = 1f - MinX;

    public override void OnParameterChanged(uint parameterId)
    {
        if (parameterId != XData.ParameterId &&
            parameterId != YData.ParameterId &&
            parameterId != _pitch.ParameterId &&
            parameterId != _sync.ParameterId &&
            parameterId != _level.ParameterId &&
            parameterId != _fmShapeX.ParameterId &&
            parameterId != _fmShapeY.ParameterId &&
            parameterId != _fmPitch.ParameterId &&
            parameterId != _fmSync.ParameterId &&
            parameterId != _fmLevel.ParameterId)
            return;

        RequestRender();
    }

    internal override void RenderCore(IDrawingContext context)
    {
        var fmLevel = (float)_fmLevel.PlainValue;
        if (_level.NormalizedValue == 0.0)
        {
            // NOP
        }
        else if (fmLevel == 0f)
        {
            context.DrawModulatorGraph(_backgroundRect + GlobalRect.Location, new GraphParameters
            {
                X = Math.Clamp((float)XData.NormalizedValue, MinX, MaxX),
                Y = (float)YData.PlainValue,
                Pitch = (float)(_pitch.Value * 2.0),
                Period = _sync.Value ? 0.5f : 1f,
            });
        }
        else
        {
            context.DrawCarrierGraph(_backgroundRect + GlobalRect.Location, new GraphParameters
            {
                X = Math.Clamp((float)XData.NormalizedValue, MinX, MaxX),
                Y = (float)YData.PlainValue,
                Pitch = (float)(_pitch.Value * 2.0),
                Period = _sync.Value ? 0.5f : 1f,
            }, new FmParameters
            {
                X = Math.Clamp((float)_fmShapeX.NormalizedValue, MinX, MaxX),
                Y = (float)_fmShapeY.PlainValue,
                Pitch = (float)(_fmPitch.Value * 2.0),
                Period = _fmSync.Value ? 0.5f : 1f,
                Level = fmLevel * 0.5f,
            });
        }

        base.RenderCore(context);
    }
}
