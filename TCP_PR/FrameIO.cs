using System.Buffers.Binary;
using System.Text;

namespace TCP_PR;

public static class FrameIO
{
    public const int MaxFrameSize = 64 * 1024;
    private static readonly UTF8Encoding Utf8Strict = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    public static async Task WriteFrameAsync(Stream stream, string text, CancellationToken ct = default)
    {
        byte[] body = Utf8Strict.GetBytes(text);
        if (body.Length > MaxFrameSize)
            throw new InvalidOperationException($"Кадр {body.Length} Б превышает лимит {MaxFrameSize} Б.");

        byte[] header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, body.Length);

        await stream.WriteAsync(header, ct);
        if (body.Length > 0)
            await stream.WriteAsync(body, ct);
        await stream.FlushAsync(ct);
    }

    public static async Task<string?> ReadFrameAsync(Stream stream, CancellationToken ct = default)
    {
        byte[] header = new byte[4];
        int headerRead = 0;

        while (headerRead < header.Length)
        {
            int n = await stream.ReadAsync(header.AsMemory(headerRead), ct);
            if (n == 0)
            {
                if (headerRead == 0)
                    return null;

                throw new EndOfStreamException("Соединение оборвалось внутри заголовка кадра.");
            }

            headerRead += n;
        }

        int length = BinaryPrimitives.ReadInt32BigEndian(header);
        if (length < 0 || length > MaxFrameSize)
            throw new InvalidDataException($"Недопустимая длина кадра: {length} Б.");

        byte[] body = new byte[length];
        int bodyRead = 0;

        while (bodyRead < length)
        {
            int n = await stream.ReadAsync(body.AsMemory(bodyRead), ct);
            if (n == 0)
                throw new EndOfStreamException("Соединение оборвалось внутри тела кадра.");

            bodyRead += n;
        }

        return Utf8Strict.GetString(body);
    }
}
