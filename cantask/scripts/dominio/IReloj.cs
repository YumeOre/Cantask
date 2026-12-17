using System;

public interface IReloj
{
	DateTimeOffset AhoraUtc { get; }
	TimeZoneInfo ZonaLocal { get; }
}
