namespace PdfRpt.Core.Helper;

/// <summary>
///     Embedded resources helper class.
/// </summary>
public static class StreamHelper
{
    /// <summary>
    ///     Reads an embedded resource
    /// </summary>
    /// <param name="fileName">embedded resource file</param>
    /// <returns>embedded resource</returns>
    public static byte[] GetResourceByName(string fileName)
    {
#if NET40
        var assembly = Assembly.GetExecutingAssembly();
#else
        var assembly = typeof(StreamHelper).GetTypeInfo().Assembly;
#endif
        using var stream = assembly.GetManifestResourceStream(fileName) ?? throw new KeyNotFoundException(fileName);

        return stream.StreamToBytes();
    }

    /// <summary>
    ///     Converts StreamToBytes
    /// </summary>
    /// <param name="input">stream</param>
    /// <returns>array of bytes</returns>
    public static byte[] StreamToBytes(this Stream input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        var capacity = input.CanSeek ? (int)input.Length : 0;

        using var output = new MemoryStream(capacity);

        int readLength;
        var buffer = new byte[4096];

        do
        {
            readLength = input.Read(buffer, offset: 0, buffer.Length);
            output.Write(buffer, offset: 0, readLength);
        }
        while (readLength != 0);

        return output.ToArray();
    }

    /// <summary>
    ///     Tries to Reopen the stream for writing.
    /// </summary>
    /// <param name="stream">input stream</param>
    /// <returns></returns>
#pragma warning disable IDISP015
    public static Stream ReopenForWriting(this Stream stream)
#pragma warning restore IDISP015
    {
        if (stream is null)
        {
            throw new ArgumentNullException(nameof(stream));
        }

        if (stream is { CanRead: true, CanSeek: true, CanWrite: true })
        {
            stream.Position = 0;
            stream.SetLength(value: 0);

            return stream;
        }

        if (stream is FileStream fileStream)
        {
            var name = fileStream.Name;
#pragma warning disable IDISP007
            fileStream.Dispose();
#pragma warning restore IDISP007

            return new FileStream(name, FileMode.Create, FileAccess.Write);
        }

        return new MemoryStream();
    }

    /// <summary>
    ///     Tries to Reopen the stream for reading.
    /// </summary>
    /// <param name="stream">input stream</param>
    /// <returns></returns>
#pragma warning disable IDISP015
    public static Stream ReopenForReading(this Stream stream)
#pragma warning restore IDISP015
    {
        if (stream is null)
        {
            throw new ArgumentNullException(nameof(stream));
        }

        if (stream is { CanRead: true, CanSeek: true })
        {
            stream.Position = 0;

            return stream;
        }

        if (stream is FileStream fileStream)
        {
            var name = fileStream.Name;
#pragma warning disable IDISP007
            fileStream.Dispose();
#pragma warning restore IDISP007

            return new FileStream(name, FileMode.Open, FileAccess.Read,
                FileShare.Read);
        }

        if (stream is MemoryStream memoryStream)
        {
            var buffer = memoryStream.ToArray();
#pragma warning disable IDISP007
            memoryStream.Dispose();
#pragma warning restore IDISP007

            return new MemoryStream(buffer);
        }

        throw new InvalidOperationException(message: "Can not ReopenForReading.");
    }
}
