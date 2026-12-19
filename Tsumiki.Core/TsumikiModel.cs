using System.Buffers.Binary;
using Tsumiki.Metadata;
using VpBridge;
using VpBridge.Metadata;

namespace Tsumiki.Core;

[VstModel("Tsumiki", typeof(ITsumikiModel))]
public partial class TsumikiModel
{
    private const uint MaximumNormalParameterId = 999;
    private const uint MinimumTuningParameterId = 1000;
    private const int CountSize = sizeof(ushort);
    private const int EntrySize = sizeof(ushort) + sizeof(double);

    /// <summary>
    /// <see cref="SaveMode"/> に応じたパラメータの値を書き込みます。
    /// 既存のプリセットやプロジェクトとの互換性のため、NPlug 版と同じ形式 (リトルエンディアンの件数 ushort と、ID ushort・正規化値 double の組の列) で保存します。
    /// </summary>
    [InitTiming]
    public override void SaveState(IBStream state)
    {
        var (minimumParameterId, maximumParameterId) = SaveMode switch
        {
            SaveMode.TimbreOnly => (0u, MaximumNormalParameterId),
            SaveMode.TuningOnly => (MinimumTuningParameterId, (uint)ushort.MaxValue),
            _ => (0u, (uint)ushort.MaxValue),
        };

        var parameters = ((IContainer<uint, IAudioParameter>)this).GetAll();
        var buffer = new byte[CountSize + EntrySize * parameters.Length];
        var count = 0;
        foreach (var parameter in parameters)
        {
            var parameterId = parameter.ParameterId;
            if (minimumParameterId <= parameterId && parameterId < maximumParameterId)
            {
                var entry = buffer.AsSpan(CountSize + EntrySize * count, EntrySize);
                BinaryPrimitives.WriteUInt16LittleEndian(entry, (ushort)parameterId);
                BinaryPrimitives.WriteDoubleLittleEndian(entry[sizeof(ushort)..], parameter.NormalizedValue);
                count++;
            }
        }

        BinaryPrimitives.WriteUInt16LittleEndian(buffer, (ushort)count);
        state.WriteBlock<byte>(buffer.AsSpan(0, CountSize + EntrySize * count));
    }

    /// <summary>
    /// <see cref="SaveState(IBStream)"/> で書き込んだ値を読み込みます。
    /// 含まれないパラメータの値は変更しないため、<see cref="SaveMode"/> で一部だけを保存したプリセットは現在の値に重ねて適用されます。
    /// </summary>
    [InitTiming]
    public override void LoadState(IBStream state)
    {
        Span<byte> countBuffer = stackalloc byte[CountSize];
        state.ReadBlock(countBuffer);
        var count = BinaryPrimitives.ReadUInt16LittleEndian(countBuffer);
        var body = new byte[EntrySize * count];
        state.ReadBlock<byte>(body);

        var wasLoadingState = IsLoadingState;
        IsLoadingState = true;
        try
        {
            // パラメータごとに変更通知が発生して再計算が繰り返されないよう、通知をまとめる
            using var aggregation = BeginAggregateEvent();
            for (var i = 0; i < count; i++)
            {
                var entry = body.AsSpan(EntrySize * i, EntrySize);
                var parameterId = BinaryPrimitives.ReadUInt16LittleEndian(entry);
                var value = BinaryPrimitives.ReadDoubleLittleEndian(entry[sizeof(ushort)..]);
                if (double.IsFinite(value) && TryGetParameterById(parameterId, out var parameter))
                {
                    ((IAudioParameter)parameter).NormalizedValue = value;
                }
            }
        }
        finally
        {
            IsLoadingState = wasLoadingState;
        }
    }
}

partial class TuningUnitUnit
{
    public ChannelTuningUnitUnit[] AllChannels => field ??=
    [
        Channel1,
        Channel2,
        Channel3,
        Channel4,
        Channel5,
        Channel6,
        Channel7,
        Channel8,
        Channel9,
        Channel10,
        Channel11,
        Channel12,
        Channel13,
        Channel14,
        Channel15,
        Channel16,
    ];
}

partial class ChannelTuningUnitUnit
{
    public ContinuousAudioParameter[] AllPitchParameters => field ??=
    [
        Pitch000Parameter,
        Pitch001Parameter,
        Pitch002Parameter,
        Pitch003Parameter,
        Pitch004Parameter,
        Pitch005Parameter,
        Pitch006Parameter,
        Pitch007Parameter,
        Pitch008Parameter,
        Pitch009Parameter,
        Pitch010Parameter,
        Pitch011Parameter,
        Pitch012Parameter,
        Pitch013Parameter,
        Pitch014Parameter,
        Pitch015Parameter,
        Pitch016Parameter,
        Pitch017Parameter,
        Pitch018Parameter,
        Pitch019Parameter,
        Pitch020Parameter,
        Pitch021Parameter,
        Pitch022Parameter,
        Pitch023Parameter,
        Pitch024Parameter,
        Pitch025Parameter,
        Pitch026Parameter,
        Pitch027Parameter,
        Pitch028Parameter,
        Pitch029Parameter,
        Pitch030Parameter,
        Pitch031Parameter,
        Pitch032Parameter,
        Pitch033Parameter,
        Pitch034Parameter,
        Pitch035Parameter,
        Pitch036Parameter,
        Pitch037Parameter,
        Pitch038Parameter,
        Pitch039Parameter,
        Pitch040Parameter,
        Pitch041Parameter,
        Pitch042Parameter,
        Pitch043Parameter,
        Pitch044Parameter,
        Pitch045Parameter,
        Pitch046Parameter,
        Pitch047Parameter,
        Pitch048Parameter,
        Pitch049Parameter,
        Pitch050Parameter,
        Pitch051Parameter,
        Pitch052Parameter,
        Pitch053Parameter,
        Pitch054Parameter,
        Pitch055Parameter,
        Pitch056Parameter,
        Pitch057Parameter,
        Pitch058Parameter,
        Pitch059Parameter,
        Pitch060Parameter,
        Pitch061Parameter,
        Pitch062Parameter,
        Pitch063Parameter,
        Pitch064Parameter,
        Pitch065Parameter,
        Pitch066Parameter,
        Pitch067Parameter,
        Pitch068Parameter,
        Pitch069Parameter,
        Pitch070Parameter,
        Pitch071Parameter,
        Pitch072Parameter,
        Pitch073Parameter,
        Pitch074Parameter,
        Pitch075Parameter,
        Pitch076Parameter,
        Pitch077Parameter,
        Pitch078Parameter,
        Pitch079Parameter,
        Pitch080Parameter,
        Pitch081Parameter,
        Pitch082Parameter,
        Pitch083Parameter,
        Pitch084Parameter,
        Pitch085Parameter,
        Pitch086Parameter,
        Pitch087Parameter,
        Pitch088Parameter,
        Pitch089Parameter,
        Pitch090Parameter,
        Pitch091Parameter,
        Pitch092Parameter,
        Pitch093Parameter,
        Pitch094Parameter,
        Pitch095Parameter,
        Pitch096Parameter,
        Pitch097Parameter,
        Pitch098Parameter,
        Pitch099Parameter,
        Pitch100Parameter,
        Pitch101Parameter,
        Pitch102Parameter,
        Pitch103Parameter,
        Pitch104Parameter,
        Pitch105Parameter,
        Pitch106Parameter,
        Pitch107Parameter,
        Pitch108Parameter,
        Pitch109Parameter,
        Pitch110Parameter,
        Pitch111Parameter,
        Pitch112Parameter,
        Pitch113Parameter,
        Pitch114Parameter,
        Pitch115Parameter,
        Pitch116Parameter,
        Pitch117Parameter,
        Pitch118Parameter,
        Pitch119Parameter,
        Pitch120Parameter,
        Pitch121Parameter,
        Pitch122Parameter,
        Pitch123Parameter,
        Pitch124Parameter,
        Pitch125Parameter,
        Pitch126Parameter,
        Pitch127Parameter,
    ];
}
