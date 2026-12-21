using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Soenneker.Playwrights.Crawler;

internal sealed class PageResponseBuffer
{
    private readonly Lock _gate = new();
    private List<IResponse>? _pending = new(64);

    internal void Add(object? sender, IResponse response)
    {
        if (response is null)
            return;

        lock (_gate)
            _pending?.Add(response);
    }

    internal IReadOnlyList<IResponse> Take()
    {
        lock (_gate)
        {
            // Transfer ownership to storage. Late callbacks cannot modify the snapshot.
            IReadOnlyList<IResponse>? snapshot = _pending;
            _pending = null;
            return snapshot ?? Array.Empty<IResponse>();
        }
    }
}
