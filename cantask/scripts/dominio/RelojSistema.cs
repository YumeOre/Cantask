using System;

public sealed class RelojSistema : IReloj
{
	public DateTimeOffset AhoraUtc => DateTimeOffset.UtcNow;
	public TimeZoneInfo ZonaLocal => TimeZoneInfo.Local;
}
