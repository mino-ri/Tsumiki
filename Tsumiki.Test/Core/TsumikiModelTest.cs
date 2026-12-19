using Tsumiki.Core;

namespace Tsumiki.Test.Core;

public static class TsumikiModelTest
{
    private static byte[] Save(TsumikiModel model)
    {
        var stream = new MemoryBStream();
        model.SaveState(stream);
        return stream.ToArray();
    }

    [Fact]
    public static void SaveState_保存した値をLoadStateで復元できる()
    {
        var source = new TsumikiModel();
        source.Master = 0.25f;
        source.A1.Pitch = 2.5;
        source.Input.StackMode = StackMode.Harmonic;
        source.Tuning.Channel3.RatioN = 7;

        var destination = new TsumikiModel();
        destination.LoadState(new MemoryBStream(Save(source)));

        Assert.Equal(0.25f, destination.Master);
        Assert.Equal(2.5, destination.A1.Pitch);
        Assert.Equal(StackMode.Harmonic, destination.Input.StackMode);
        Assert.Equal(7, destination.Tuning.Channel3.RatioN);
    }

    [Fact]
    public static void SaveState_TimbreOnlyでは調律パラメータを保存しない()
    {
        var source = new TsumikiModel();
        source.SaveMode = SaveMode.TimbreOnly;
        source.Master = 0.25f;
        source.Tuning.Root = 10;

        var destination = new TsumikiModel();
        destination.Tuning.Root = 20;
        destination.LoadState(new MemoryBStream(Save(source)));

        Assert.Equal(0.25f, destination.Master);
        Assert.Equal(20, destination.Tuning.Root);
        Assert.Equal(SaveMode.Full, destination.SaveMode);
    }

    [Fact]
    public static void SaveState_TuningOnlyでは音色パラメータを保存しない()
    {
        var source = new TsumikiModel();
        source.SaveMode = SaveMode.TuningOnly;
        source.Master = 0.25f;
        source.Tuning.Root = 10;

        var destination = new TsumikiModel();
        destination.LoadState(new MemoryBStream(Save(source)));

        Assert.Equal(0.5f, destination.Master);
        Assert.Equal(10, destination.Tuning.Root);
    }

    [Fact]
    public static void LoadState_NPlug版の形式のデータを読み込める()
    {
        // 件数 (ushort)、パラメータ ID (ushort) と正規化値 (double) の組を、リトルエンディアンで並べた形式
        var data = new byte[2 + 10];
        BitConverter.TryWriteBytes(data.AsSpan(0, 2), (ushort)1);
        BitConverter.TryWriteBytes(data.AsSpan(2, 2), (ushort)2);
        BitConverter.TryWriteBytes(data.AsSpan(4, 8), 0.75);

        var model = new TsumikiModel();
        model.LoadState(new MemoryBStream(data));

        Assert.Equal(0.75f, model.Master);
    }

    [Fact]
    public static void LoadState_読み込み中の変更通知はまとめて発生する()
    {
        var source = new TsumikiModel();
        source.Master = 0.25f;
        source.A1.Pitch = 2.5;

        var destination = new TsumikiModel();
        var notificationCount = 0;
        destination.ParameterValueChanged += _ => notificationCount++;
        destination.LoadState(new MemoryBStream(Save(source)));

        Assert.Equal(1, notificationCount);
    }
}
