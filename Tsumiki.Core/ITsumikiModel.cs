using VpBridge.Metadata;

namespace Tsumiki.Core;

public interface ITsumikiModel
{
    [VstParameter(2, 0.5, 0.0, 1.0)]
    float Master { get; set; }

    [VstParameter(3, 0.0, -1.0, 1.0)]
    float PitchBend { get; set; }

    [VstParameter(4, 0.0, 0.0, 1.0)]
    float Wheel { get; set; }

    [VstParameter(5, 0.0, 0.0, 1.0)]
    float AfterTouch { get; set; }

    [VstUnit(1, 6)]
    IInputUnit Input { get; }
    
    [VstUnit(2, 20)]
    ICarrierUnit A1 { get; }
    
    [VstUnit(3, 40)]
    IModulatorUnit A2 { get; }
    
    [VstUnit(4, 50)]
    ICarrierUnit B1 { get; }

    [VstUnit(5, 70)]
    IModulatorUnit B2 { get; }
    
    [VstUnit(6, 80)]
    IFilterUnit Filter { get; }

    [VstUnit(7, 90)]
    IDelayUnit Delay { get; }

    [VstUnit(8, 100)]
    IModulationUnit Modulation { get; }

    [VstStringListParameter(999)]
    SaveMode SaveMode { get; set; }

    [VstUnit(9, 1000)]
    ITuningUnit Tuning { get; }
}

public enum StackMode
{
    Unison,
    Harmonic,
}

public interface IInputUnit
{
    [VstParameter(0, 12, 0, 12, StepCount = 12)]
    int Bend { get; set; }

    [VstParameter(1, 0, -1, 100, StepCount = 101)]
    int Glide { get; set; }

    [VstParameter(2, 0, -8, 8, StepCount = 16)]
    int Octave { get; set; }

    [VstParameter(3, 1, 1, MathT.MaxStackCount, StepCount = 6)]
    int Stack { get; set; }

    [VstStringListParameter(4)]
    StackMode StackMode { get; set; }

    [VstParameter(5, 10, 0, 100, StepCount = 100, Units = "dcent")]
    int StackDetune { get; set; }

    [VstParameter(6, 0.0, -1.0, 1.0)]
    float StackStereo { get; set; }
}

// VpBridge.ModelGenerator は継承元インターフェイスのメンバーを生成対象にしないため、
// ユニットとして使うインターフェイスでは、継承元のパラメータを new で再宣言して属性を付ける
public interface IOperatorUnit : IEnvelopeUnit
{
    float Level { get; set; }

    double Pitch { get; set; }

    bool Sync { get; set; }

    float ShapeX { get; set; }

    float ShapeY { get; set; }
}

public interface ICarrierUnit : IOperatorUnit
{
    [VstParameter(0, 40, 0, 80, StepCount = 80)]
    new int Attack { get; set; }

    [VstParameter(1, 40, 0, 80, StepCount = 80)]
    new int Decay { get; set; }

    [VstParameter(2, 0.5, 0.0, 1.0)]
    new float Sustain { get; set; }

    [VstParameter(3, 40, 0, 80, StepCount = 80)]
    new int Release { get; set; }

    [VstParameter(4, 0.5, 0.0, 1.0)]
    new float Level { get; set; }

    [VstParameter(5, 1.0, 0.0, 16.0)]
    new double Pitch { get; set; }

    [VstBoolParameter(6, false)]
    new bool Sync { get; set; }

    [VstParameter(7, 0.0, -1.0, 1.0)]
    new float ShapeX { get; set; }

    [VstParameter(8, 0.0, -1.0, 1.0)]
    new float ShapeY { get; set; }

    [VstParameter(9, 0.0, -1.0, 1.0)]
    float Pan { get; set; }
}

public interface IModulatorUnit : IOperatorUnit
{
    [VstParameter(0, 40, 0, 80, StepCount = 80)]
    new int Attack { get; set; }

    [VstParameter(1, 40, 0, 80, StepCount = 80)]
    new int Decay { get; set; }

    [VstParameter(2, 0.5, 0.0, 1.0)]
    new float Sustain { get; set; }

    [VstParameter(3, 40, 0, 80, StepCount = 80)]
    new int Release { get; set; }

    [VstParameter(4, 0.5, 0.0, 1.0)]
    new float Level { get; set; }

    [VstParameter(5, 1.0, 0.0, 16.0)]
    new double Pitch { get; set; }

    [VstBoolParameter(6, false)]
    new bool Sync { get; set; }

    [VstParameter(7, 0.0, -1.0, 1.0)]
    new float ShapeX { get; set; }

    [VstParameter(8, 0.0, -1.0, 1.0)]
    new float ShapeY { get; set; }
}

public interface IFilterUnit
{
    [VstParameter(0, 0.0, 0.0, 1.0)]
    float Mix { get; set; }

    [VstParameter(1, 0, -64, 64)]
    int Cutoff { get; set; }

    [VstParameter(2, 0.49, 0.0, 0.98)]
    float Resonance { get; set; }
}

public interface IDelayUnit
{
    [VstParameter(0, 0.0, 0.0, 1.0)]
    float Mix { get; set; }

    [VstParameter(1, 250, 2, 514, Units = "ms")]
    int Delay { get; set; }

    [VstParameter(2, 0.5, 0.0, 1.0)]
    float Feedback { get; set; }

    [VstBoolParameter(3, false)]
    bool Cross { get; set; }

    [VstParameter(4, 50, 20, 120, StepCount = 100)]
    int LowCut { get; set; }

    [VstParameter(5, 90, 20, 120, StepCount = 100)]
    int HighCut { get; set; }
}

public interface IModulationUnit
{
    [VstUnit(11, 0)]
    ILfoUnit Lfo { get; }

    [VstUnit(12, 5)]
    IModulationEnvelopeUnit Envelope { get; }

    [VstUnit(14, 15)]
    IModulationSourceUnit LfoSpeed { get; }

    [VstUnit(15, 20)]
    IModulationSourceUnit LfoLevel { get; }

    [VstUnit(16, 25)]
    IModulationSourceUnit APitch { get; }

    [VstUnit(17, 30)]
    IModulationSourceUnit APan { get; }

    [VstUnit(18, 35)]
    IModulationSourceUnit A1Level { get; }

    [VstUnit(19, 40)]
    IModulationSourceUnit A2Level { get; }

    [VstUnit(20, 45)]
    IModulationSourceUnit BPitch { get; }

    [VstUnit(21, 50)]
    IModulationSourceUnit BPan { get; }

    [VstUnit(22, 55)]
    IModulationSourceUnit B1Level { get; }

    [VstUnit(23, 60)]
    IModulationSourceUnit B2Level { get; }

    [VstUnit(24, 65)]
    IModulationSourceUnit FilterCutoff { get; }

    [VstUnit(25, 70)]
    IModulationSourceUnit FilterResonance { get; }

    [VstUnit(26, 75)]
    IModulationSourceUnit FilterMix { get; }
}

public interface IModulationSourceUnit
{
    [VstParameter(0, 0.0, -1.0, 1.0)]
    double Lfo { get; set; }

    [VstParameter(1, 0.0, -1.0, 1.0)]
    double Env { get; set; }

    [VstParameter(2, 0.0, -1.0, 1.0)]
    double Wheel { get; set; }

    [VstParameter(3, 0.0, -1.0, 1.0)]
    double Velocity { get; set; }

    [VstParameter(4, 0.0, -1.0, 1.0)]
    double Pressure { get; set; }
}

public interface IEnvelopeUnit
{
    int Attack { get; set; }

    int Decay { get; set; }

    float Sustain { get; set; }

    int Release { get; set; }
}

public interface IModulationEnvelopeUnit : IEnvelopeUnit
{
    [VstParameter(0, 40, 0, 80, StepCount = 80)]
    new int Attack { get; set; }

    [VstParameter(1, 40, 0, 80, StepCount = 80)]
    new int Decay { get; set; }

    [VstParameter(2, 0.5, 0.0, 1.0)]
    new float Sustain { get; set; }

    [VstParameter(3, 40, 0, 80, StepCount = 80)]
    new int Release { get; set; }

    [VstParameter(4, 1.0, 0.0, 1.0)]
    float Level { get; set; }
}

public interface ILfoUnit
{
    [VstParameter(0, 1.0, 0.0, 1.0)]
    float Level { get; set; }

    [VstParameter(1, 4.0, 0.0, 80.0, Units = "Hz")]
    double Speed { get; set; }

    [VstParameter(2, 0.0, -1.0, 1.0)]
    float ShapeX { get; set; }

    [VstParameter(3, 0.0, -1.0, 1.0)]
    float ShapeY { get; set; }
}

public enum SaveMode
{
    Full,
    TimbreOnly,
    TuningOnly,
}

public interface ITuningUnit
{
    [VstParameter(0, 60, 0, 128, StepCount = 128)]
    int Root { get; set; }

    [VstParameter(1, 12, 1, 127, StepCount = 126)]
    int KeyPeriod { get; set; }

    [VstUnit(31, 50)]
    IChannelTuningUnit Channel1 { get; }

    [VstUnit(32, 200)]
    IChannelTuningUnit Channel2 { get; }

    [VstUnit(33, 350)]
    IChannelTuningUnit Channel3 { get; }

    [VstUnit(34, 500)]
    IChannelTuningUnit Channel4 { get; }

    [VstUnit(35, 650)]
    IChannelTuningUnit Channel5 { get; }

    [VstUnit(36, 800)]
    IChannelTuningUnit Channel6 { get; }

    [VstUnit(37, 950)]
    IChannelTuningUnit Channel7 { get; }

    [VstUnit(38, 1100)]
    IChannelTuningUnit Channel8 { get; }

    [VstUnit(39, 1250)]
    IChannelTuningUnit Channel9 { get; }

    [VstUnit(40, 1400)]
    IChannelTuningUnit Channel10 { get; }

    [VstUnit(41, 1550)]
    IChannelTuningUnit Channel11 { get; }

    [VstUnit(42, 1700)]
    IChannelTuningUnit Channel12 { get; }

    [VstUnit(43, 1850)]
    IChannelTuningUnit Channel13 { get; }

    [VstUnit(44, 2000)]
    IChannelTuningUnit Channel14 { get; }

    [VstUnit(45, 2150)]
    IChannelTuningUnit Channel15 { get; }

    [VstUnit(46, 2300)]
    IChannelTuningUnit Channel16 { get; }
}

public interface IChannelTuningUnit
{
    [VstParameter(0, 0, 0, 127, StepCount = 127)]
    int Offset { get; set; }

    [VstParameter(1, 1, 1, 999, StepCount = 998)]
    int RatioN { get; set; }

    [VstParameter(2, 1, 1, 999, StepCount = 998)]
    int RatioD { get; set; }

    [VstParameter(3, 1, 0, 999, StepCount = 999)]
    int RatioPn { get; set; }

    [VstParameter(4, 1, 1, 999, StepCount = 998)]
    int RatioPd { get; set; }

    [VstParameter(5, 2, 1, 999, StepCount = 998)]
    int GeneratorN { get; set; }

    [VstParameter(6, 1, 1, 999, StepCount = 998)]
    int GeneratorD { get; set; }

    [VstParameter(7, 1, 0, 999, StepCount = 999)]
    int GeneratorPn { get; set; }

    [VstParameter(8, 12, 1, 999, StepCount = 998)]
    int GeneratorPd { get; set; }

    [VstParameter(9, 2, 1, 999, StepCount = 998)]
    int PeriodN { get; set; }

    [VstParameter(10, 1, 1, 999, StepCount = 998)]
    int PeriodD { get; set; }

    [VstParameter(11, 1, 0, 999, StepCount = 999)]
    int PeriodPn { get; set; }

    [VstParameter(12, 1, 1, 999, StepCount = 998)]
    int PeriodPd { get; set; }

    [VstBoolParameter(13, false)]
    bool IsCustomPitch { get; set; }

    [VstParameter(20, 0.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch000 { get; set; }
    [VstParameter(21, 1.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch001 { get; set; }
    [VstParameter(22, 2.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch002 { get; set; }
    [VstParameter(23, 3.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch003 { get; set; }
    [VstParameter(24, 4.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch004 { get; set; }
    [VstParameter(25, 5.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch005 { get; set; }
    [VstParameter(26, 6.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch006 { get; set; }
    [VstParameter(27, 7.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch007 { get; set; }
    [VstParameter(28, 8.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch008 { get; set; }
    [VstParameter(29, 9.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch009 { get; set; }
    [VstParameter(30, 10.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch010 { get; set; }
    [VstParameter(31, 11.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch011 { get; set; }
    [VstParameter(32, 12.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch012 { get; set; }
    [VstParameter(33, 13.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch013 { get; set; }
    [VstParameter(34, 14.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch014 { get; set; }
    [VstParameter(35, 15.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch015 { get; set; }
    [VstParameter(36, 16.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch016 { get; set; }
    [VstParameter(37, 17.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch017 { get; set; }
    [VstParameter(38, 18.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch018 { get; set; }
    [VstParameter(39, 19.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch019 { get; set; }
    [VstParameter(40, 20.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch020 { get; set; }
    [VstParameter(41, 21.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch021 { get; set; }
    [VstParameter(42, 22.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch022 { get; set; }
    [VstParameter(43, 23.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch023 { get; set; }
    [VstParameter(44, 24.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch024 { get; set; }
    [VstParameter(45, 25.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch025 { get; set; }
    [VstParameter(46, 26.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch026 { get; set; }
    [VstParameter(47, 27.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch027 { get; set; }
    [VstParameter(48, 28.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch028 { get; set; }
    [VstParameter(49, 29.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch029 { get; set; }
    [VstParameter(50, 30.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch030 { get; set; }
    [VstParameter(51, 31.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch031 { get; set; }
    [VstParameter(52, 32.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch032 { get; set; }
    [VstParameter(53, 33.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch033 { get; set; }
    [VstParameter(54, 34.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch034 { get; set; }
    [VstParameter(55, 35.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch035 { get; set; }
    [VstParameter(56, 36.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch036 { get; set; }
    [VstParameter(57, 37.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch037 { get; set; }
    [VstParameter(58, 38.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch038 { get; set; }
    [VstParameter(59, 39.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch039 { get; set; }
    [VstParameter(60, 40.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch040 { get; set; }
    [VstParameter(61, 41.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch041 { get; set; }
    [VstParameter(62, 42.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch042 { get; set; }
    [VstParameter(63, 43.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch043 { get; set; }
    [VstParameter(64, 44.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch044 { get; set; }
    [VstParameter(65, 45.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch045 { get; set; }
    [VstParameter(66, 46.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch046 { get; set; }
    [VstParameter(67, 47.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch047 { get; set; }
    [VstParameter(68, 48.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch048 { get; set; }
    [VstParameter(69, 49.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch049 { get; set; }
    [VstParameter(70, 50.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch050 { get; set; }
    [VstParameter(71, 51.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch051 { get; set; }
    [VstParameter(72, 52.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch052 { get; set; }
    [VstParameter(73, 53.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch053 { get; set; }
    [VstParameter(74, 54.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch054 { get; set; }
    [VstParameter(75, 55.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch055 { get; set; }
    [VstParameter(76, 56.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch056 { get; set; }
    [VstParameter(77, 57.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch057 { get; set; }
    [VstParameter(78, 58.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch058 { get; set; }
    [VstParameter(79, 59.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch059 { get; set; }
    [VstParameter(80, 60.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch060 { get; set; }
    [VstParameter(81, 61.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch061 { get; set; }
    [VstParameter(82, 62.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch062 { get; set; }
    [VstParameter(83, 63.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch063 { get; set; }
    [VstParameter(84, 64.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch064 { get; set; }
    [VstParameter(85, 65.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch065 { get; set; }
    [VstParameter(86, 66.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch066 { get; set; }
    [VstParameter(87, 67.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch067 { get; set; }
    [VstParameter(88, 68.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch068 { get; set; }
    [VstParameter(89, 69.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch069 { get; set; }
    [VstParameter(90, 70.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch070 { get; set; }
    [VstParameter(91, 71.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch071 { get; set; }
    [VstParameter(92, 72.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch072 { get; set; }
    [VstParameter(93, 73.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch073 { get; set; }
    [VstParameter(94, 74.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch074 { get; set; }
    [VstParameter(95, 75.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch075 { get; set; }
    [VstParameter(96, 76.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch076 { get; set; }
    [VstParameter(97, 77.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch077 { get; set; }
    [VstParameter(98, 78.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch078 { get; set; }
    [VstParameter(99, 79.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch079 { get; set; }
    [VstParameter(100, 80.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch080 { get; set; }
    [VstParameter(101, 81.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch081 { get; set; }
    [VstParameter(102, 82.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch082 { get; set; }
    [VstParameter(103, 83.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch083 { get; set; }
    [VstParameter(104, 84.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch084 { get; set; }
    [VstParameter(105, 85.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch085 { get; set; }
    [VstParameter(106, 86.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch086 { get; set; }
    [VstParameter(107, 87.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch087 { get; set; }
    [VstParameter(108, 88.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch088 { get; set; }
    [VstParameter(109, 89.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch089 { get; set; }
    [VstParameter(110, 90.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch090 { get; set; }
    [VstParameter(111, 91.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch091 { get; set; }
    [VstParameter(112, 92.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch092 { get; set; }
    [VstParameter(113, 93.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch093 { get; set; }
    [VstParameter(114, 94.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch094 { get; set; }
    [VstParameter(115, 95.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch095 { get; set; }
    [VstParameter(116, 96.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch096 { get; set; }
    [VstParameter(117, 97.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch097 { get; set; }
    [VstParameter(118, 98.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch098 { get; set; }
    [VstParameter(119, 99.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch099 { get; set; }
    [VstParameter(120, 100.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch100 { get; set; }
    [VstParameter(121, 101.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch101 { get; set; }
    [VstParameter(122, 102.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch102 { get; set; }
    [VstParameter(123, 103.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch103 { get; set; }
    [VstParameter(124, 104.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch104 { get; set; }
    [VstParameter(125, 105.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch105 { get; set; }
    [VstParameter(126, 106.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch106 { get; set; }
    [VstParameter(127, 107.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch107 { get; set; }
    [VstParameter(128, 108.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch108 { get; set; }
    [VstParameter(129, 109.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch109 { get; set; }
    [VstParameter(130, 110.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch110 { get; set; }
    [VstParameter(131, 111.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch111 { get; set; }
    [VstParameter(132, 112.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch112 { get; set; }
    [VstParameter(133, 113.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch113 { get; set; }
    [VstParameter(134, 114.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch114 { get; set; }
    [VstParameter(135, 115.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch115 { get; set; }
    [VstParameter(136, 116.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch116 { get; set; }
    [VstParameter(137, 117.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch117 { get; set; }
    [VstParameter(138, 118.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch118 { get; set; }
    [VstParameter(139, 119.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch119 { get; set; }
    [VstParameter(140, 120.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch120 { get; set; }
    [VstParameter(141, 121.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch121 { get; set; }
    [VstParameter(142, 122.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch122 { get; set; }
    [VstParameter(143, 123.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch123 { get; set; }
    [VstParameter(144, 124.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch124 { get; set; }
    [VstParameter(145, 125.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch125 { get; set; }
    [VstParameter(146, 126.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch126 { get; set; }
    [VstParameter(147, 127.0, 0.0, 128.0, Flags = VstParameterFlags.IsHidden)] double Pitch127 { get; set; }
}
