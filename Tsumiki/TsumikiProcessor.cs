using System;
using Tsumiki.Core;
using VpBridge;

namespace Tsumiki;

public class TsumikiProcessor : ModelProcessor<TsumikiModel>, IPluginClassInfoProvider
{
    public static PluginClassInfo ClassInfo { get; } = new PluginClassInfo
    {
        Category = PluginCategory.Processor,
        Name = "Tsumiki",
        ClassId = new("f6e5d4c3-b2a1-4d5e-9f8e-7d6c5b4a3210"),
        Vendor = "Minori",
        SubCategories = PluginSubCategory.Instrument,
    };

    private double _sampleRate;
    private readonly Processor _processor;

    public override Guid ControllerClassId => TsumikiController.ClassInfo.ClassId;

    public TsumikiProcessor()
    {
        _processor = new Processor(Model, 48000);
        Model.ParameterValueChanged += ParameterChanged;
        _processor.Recalculate();
    }

    protected override BusContainer CreateBusContainer()
    {
        return new BusContainer(
            eventInputBuses: [new EventBus("MIDI Input", 16)],
            audioOutputBuses: [new AudioBus("Main")]);
    }

    protected override void OnSetup(in ProcessSetup processSetup)
    {
        _sampleRate = processSetup.SampleRate;
        _processor.ChangeSampleRate(_sampleRate);
    }

    public override void OnActivate(bool isActive)
    {
        _processor.OnActive(isActive);
    }

    private void ProcessEvent(in ProcessData data)
    {
        foreach (var audioEvent in data.InputEvents)
        {
            switch (audioEvent.Type)
            {
                case EventType.NoteOnEvent:
                    ref readonly var noteOn = ref audioEvent.Content.NoteOn;
                    _processor.ReserveNote(new(new MidiNote(noteOn.Channel, noteOn.Pitch, noteOn.Velocity, noteOn.NoteId), audioEvent.SampleOffset));
                    break;

                case EventType.NoteOffEvent:
                    ref readonly var noteOff = ref audioEvent.Content.NoteOff;
                    _processor.ReserveNote(new(new MidiNote(noteOff.Channel, noteOff.Pitch, MidiNote.OffVelocity, noteOff.NoteId), audioEvent.SampleOffset));
                    break;

                case EventType.PolyPressureEvent:
                    ref readonly var polyPressure = ref audioEvent.Content.PolyPressure;
                    _processor.ReservePolyPressure(new(new MidiPolyPressure(polyPressure.Channel, polyPressure.Pitch, polyPressure.Pressure, polyPressure.NoteId), audioEvent.SampleOffset));
                    break;
            }
        }
    }

    private void ParameterChanged(ReadOnlySpan<ParameterValueChange> valueChanges)
    {
        if (valueChanges.Length == 0)
        {
            return;
        }

        _processor.Recalculate();
    }

    protected override void Process(in ProcessData data)
    {
        if (!data.ProcessContext.IsNull &&
            double.IsFinite(data.ProcessContext.Value.SampleRate) &&
            data.ProcessContext.Value.SampleRate > 0.0 &&
            _sampleRate != data.ProcessContext.Value.SampleRate)
        {
            _sampleRate = data.ProcessContext.Value.SampleRate;
            _processor.ChangeSampleRate(_sampleRate);
        }

        var leftChannel = data.GetOutputAudioBufferAsFloat32(0, 0);
        var rightChannel = data.GetOutputAudioBufferAsFloat32(0, 1);

        if (!_processor.IsActive)
        {
            leftChannel.Clear();
            rightChannel.Clear();
            return;
        }

        Model.LoadState(in data);
        ProcessEvent(in data);

        _processor.ProcessMain(leftChannel, rightChannel);
    }
}
