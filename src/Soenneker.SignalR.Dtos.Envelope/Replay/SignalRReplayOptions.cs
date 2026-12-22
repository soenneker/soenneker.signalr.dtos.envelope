using System;
using System.Collections.Generic;
using System.Threading;

namespace Soenneker.SignalR.Dtos.Envelope.Replay;

/// <summary>Bounds one synchronization operation and defines understood payload schemas. Copied at construction.</summary>
public sealed class SignalRReplayOptions
{
    internal const int DefaultPageSize = 256;
    internal const int DefaultMaxPages = 1000;
    internal const int DefaultSchema = 1;

    public int PageSize { get; set; } = DefaultPageSize;
    public int MaxPages { get; set; } = DefaultMaxPages;

    // A private marker distinguishes untouched options from an explicitly assigned null.
    private static readonly ISet<int> _uninitialized = new HashSet<int>();
    private ISet<int> _versions = _uninitialized;

    internal ISet<int>? GetConfiguredVersions()
    {
        ISet<int> versions = Volatile.Read(ref _versions);
        ArgumentNullException.ThrowIfNull(versions, "options.SupportedSchemaVersions");
        return ReferenceEquals(versions, _uninitialized) ? null : versions;
    }

    public ISet<int> SupportedSchemaVersions
    {
        get
        {
            ISet<int> versions = Volatile.Read(ref _versions);
            if (!ReferenceEquals(versions, _uninitialized))
                return versions;

            var defaults = new HashSet<int> { DefaultSchema };
            ISet<int> previous = Interlocked.CompareExchange(ref _versions, defaults, _uninitialized);
            return ReferenceEquals(previous, _uninitialized) ? defaults : previous;
        }
        set => Volatile.Write(ref _versions, value);
    }
}
