namespace CCFluentBlazor.Admin.UI.Core.Auth.Sessions
{
    // Sessions are process-local. Restarts invalidate all sessions; multi-instance hosting
    // requires a shared session store and shared data-protection keys (not supplied by the template).
    public sealed class AdminSessionStore(TimeProvider timeProvider)
    {
        private readonly Dictionary<string, Session> _sessions = new(StringComparer.Ordinal);
        private readonly object _gate = new();

        public void Create(string sessionId, TimeSpan idleTimeout, DateTimeOffset absoluteExpiresAtUtc)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);
            if (idleTimeout <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(idleTimeout));
            }

            lock (_gate)
            {
                var now = timeProvider.GetUtcNow();
                if (absoluteExpiresAtUtc <= now)
                {
                    throw new ArgumentOutOfRangeException(nameof(absoluteExpiresAtUtc));
                }

                foreach (var expiredId in _sessions.Where(pair => pair.Value.IsExpired(now)).Select(pair => pair.Key).ToArray())
                {
                    _sessions.Remove(expiredId);
                }

                _sessions.Add(sessionId, new Session(idleTimeout, now.Add(idleTimeout), absoluteExpiresAtUtc));
            }
        }

        public bool IsActive(string? sessionId, bool renew = false)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return false;
            }

            lock (_gate)
            {
                if (!_sessions.TryGetValue(sessionId, out var session))
                {
                    return false;
                }

                var now = timeProvider.GetUtcNow();
                if (session.IsExpired(now))
                {
                    _sessions.Remove(sessionId);
                    return false;
                }

                if (renew)
                {
                    _sessions[sessionId] = session with { IdleExpiresAtUtc = now.Add(session.IdleTimeout) };
                }

                return true;
            }
        }

        public void Remove(string? sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return;
            }

            lock (_gate)
            {
                _sessions.Remove(sessionId);
            }
        }

        private sealed record Session(TimeSpan IdleTimeout, DateTimeOffset IdleExpiresAtUtc, DateTimeOffset AbsoluteExpiresAtUtc)
        {
            public bool IsExpired(DateTimeOffset now) => now >= IdleExpiresAtUtc || now >= AbsoluteExpiresAtUtc;
        }
    }
}
