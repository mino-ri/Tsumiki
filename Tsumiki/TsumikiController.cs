using System;
using System.Collections.Generic;
using Tsumiki.Core;
using VpBridge;

namespace Tsumiki;

public class TsumikiController : ModelEditController<TsumikiModel>, IPluginClassInfoProvider
{
    public static PluginClassInfo ClassInfo { get; } = new PluginClassInfo
    {
        Category = PluginCategory.Controller,
        Name = "Tsumiki Controller",
        ClassId = new("a1b2c3d4-e5f6-4a5b-8c9d-0e1f2a3b4c5d"),
        Vendor = "Minori",
    };

    private const string EditorViewName = "editor";

    private readonly Dictionary<ControllerNumber, uint> _controllerAssignments;
    private TsumikiPluginView? _view;

    public TsumikiController() : base()
    {
        _controllerAssignments = new()
        {
            [ControllerNumber.PitchBend] = Model.PitchBendParameter.ParameterId,
            [ControllerNumber.CtrlModWheel] = Model.WheelParameter.ParameterId,
            [ControllerNumber.AfterTouch] = Model.AfterTouchParameter.ParameterId,
        };
        // ホストからの変更・UI からの変更・状態の読み込みはすべてこのイベントで通知される
        Model.ParameterValueChanged += OnModelParameterValueChanged;
    }

    protected override bool TryGetMidiControllerAssignment(int busIndex, short channel, ControllerNumber midiControllerNumber, out uint parameterId)
    {
        return _controllerAssignments.TryGetValue(midiControllerNumber, out parameterId);
    }

    protected override IPlugView? CreateView(string name)
    {
        TsumikiLogger.WriteAccess([name]);
        if (name != EditorViewName) return null;

        // ネイティブ側の参照が切れたビューは再利用できない可能性があるため、毎回新しく作成する
        return _view = new TsumikiPluginView(Model);
    }

    private void OnModelParameterValueChanged(ReadOnlySpan<ParameterValueChange> valueChanges)
    {
        if (_view is not { } view) return;

        foreach (var valueChange in valueChanges)
        {
            view.OnParameterChanged(valueChange.Sender.ParameterId);
        }
    }
}
