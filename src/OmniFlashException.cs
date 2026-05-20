namespace OmniFlash;

/// <summary>Exception type raised by <see cref="OmniFlashClient"/>.</summary>
public class OmniFlashException : Exception
{
    /// <summary>Business code returned by the API (200=ok, 0=biz fail), if any.</summary>
    public int? Code { get; }
    /// <summary>HTTP status code, if applicable.</summary>
    public int? Status { get; }

    public OmniFlashException(string message, int? code = null, int? status = null)
        : base(message)
    {
        Code = code;
        Status = status;
    }
}
