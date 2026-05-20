using System.Text.Json.Serialization;

namespace OmniFlash;

/// <summary>State of a generation job returned by the Omni Flash API.</summary>
public sealed class TaskInfo
{
    public const int StatusQueued  = 1;
    public const int StatusRunning = 2;
    public const int StatusSuccess = 3;
    public const int StatusFailed  = 4;

    [JsonPropertyName("task_id")]     public string  TaskId     { get; init; } = "";
    [JsonPropertyName("task_status")] public int     TaskStatus { get; init; } = StatusQueued;
    [JsonPropertyName("image_url")]   public string? ImageUrl   { get; init; }
    [JsonPropertyName("video_url")]   public string? VideoUrl   { get; init; }
    [JsonPropertyName("audio_url")]   public string? AudioUrl   { get; init; }
    [JsonPropertyName("request_id")]  public string? RequestId  { get; init; }
    [JsonPropertyName("task_type")]   public string? TaskType   { get; init; }
    [JsonPropertyName("model_id")]    public string? ModelId    { get; init; }
    [JsonPropertyName("credits")]     public int?    Credits    { get; init; }
    [JsonPropertyName("created_at")]  public long?   CreatedAt  { get; init; }
    [JsonPropertyName("msg")]         public string? Msg        { get; init; }

    [JsonIgnore]
    public bool IsDone => TaskStatus == StatusSuccess || TaskStatus == StatusFailed;

    /// <summary>Returns <see cref="VideoUrl"/>, else <see cref="ImageUrl"/>, else <see cref="AudioUrl"/>.</summary>
    [JsonIgnore]
    public string? OutputUrl => VideoUrl ?? ImageUrl ?? AudioUrl;
}
