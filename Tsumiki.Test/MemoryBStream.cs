using VpBridge;

namespace Tsumiki.Test;

/// <summary>ホストが渡すストリームの代わりに、メモリー上のバイト列を <see cref="IBStream"/> として提供します。</summary>
internal sealed class MemoryBStream : IBStream
{
    private readonly MemoryStream _stream;

    /// <summary>書き込み用の空のストリームを作成します。</summary>
    public MemoryBStream()
    {
        _stream = new MemoryStream();
    }

    /// <summary>指定したバイト列を読み込む、読み取り専用のストリームを作成します。</summary>
    public MemoryBStream(byte[] data)
    {
        _stream = new MemoryStream(data, writable: false);
    }

    public byte[] ToArray() => _stream.ToArray();

    public HResult Read(Span<byte> buffer, NullableRef<int> numBytesRead)
    {
        var count = _stream.Read(buffer);
        numBytesRead.TrySetValue(count);
        return HResult.Ok;
    }

    public HResult Write(ReadOnlySpan<byte> buffer, NullableRef<int> numBytesWritten)
    {
        if (!_stream.CanWrite)
        {
            numBytesWritten.TrySetValue(0);
            return HResult.False;
        }

        _stream.Write(buffer);
        numBytesWritten.TrySetValue(buffer.Length);
        return HResult.Ok;
    }

    public HResult Seek(long pos, StreamSeekMode mode, NullableRef<long> result)
    {
        var origin = mode switch
        {
            StreamSeekMode.Set => SeekOrigin.Begin,
            StreamSeekMode.Current => SeekOrigin.Current,
            StreamSeekMode.End => SeekOrigin.End,
            _ => throw new ArgumentOutOfRangeException(nameof(mode)),
        };
        var position = _stream.Seek(pos, origin);
        result.TrySetValue(position);
        return HResult.Ok;
    }

    public HResult Tell(out long pos)
    {
        pos = _stream.Position;
        return HResult.Ok;
    }
}
