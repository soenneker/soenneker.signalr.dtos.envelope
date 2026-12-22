using System.Collections.Generic;

namespace Soenneker.SignalR.Dtos.Envelope.Replay;

/// <summary>Bounds one synchronization operation and defines understood payload schemas. Copied at construction.</summary>
public sealed class SignalRReplayOptions
{
    internal const int DefaultPageSize = 256;
    internal const int DefaultMaxPages = 1000;
    internal const int DefaultSchema = 1;

    public int PageSize { get; set; } = DefaultPageSize;
    public int MaxPages { get; set; } = DefaultMaxPages;
    public ISet<int> SupportedSchemaVersions { get; set; } = new HashSet<int> { DefaultSchema };
}
