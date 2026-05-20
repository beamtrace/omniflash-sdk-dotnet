# OmniFlash.Sdk (.NET)

.NET client for [Gemini Omni Flash](https://omniflash.net/) — generate short video clips (with synchronized audio) and images using Google's **Gemini Omni Flash** family of models.

[Gemini Omni Flash](https://omniflash.net/) wraps the Omni Flash family (`seedance-2` for text/image → video + audio, `gpt-image-2` and `nano-banana-2` for text/image → image) behind one simple REST API.

## Install

```bash
dotnet add package OmniFlash.Sdk
```

```xml
<PackageReference Include="OmniFlash.Sdk" Version="0.1.*" />
```

## Get an API key

Sign in at **[Gemini Omni Flash](https://omniflash.net/)**, open the account page, then create an `sk-…` token.

```bash
export OMNIFLASH_API_KEY=sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
```

## Quick start

```csharp
using OmniFlash;

using var client = new OmniFlashClient(); // reads OMNIFLASH_API_KEY

var task = await client.RunAsync(new CreateTaskInput
{
    ModelId     = "seedance-2",
    Prompt      = "a kettle whistles as steam rises, cozy kitchen, warm light",
    AspectRatio = "16:9",
});

Console.WriteLine(task.VideoUrl);
Console.WriteLine(task.AudioUrl); // synchronized audio
```

## Models

| `ModelId`       | Modality           | Output                  |
| --------------- | ------------------ | ----------------------- |
| `seedance-2`    | text/image → video | `VideoUrl` + `AudioUrl` |
| `gpt-image-2`   | text/image → image | `ImageUrl`              |
| `nano-banana-2` | text/image → image | `ImageUrl`              |

## API

- `new OmniFlashClient(string? apiKey, string? baseUrl, HttpClient? httpClient)` — reads `OMNIFLASH_API_KEY` if `apiKey` is null.
- `client.CreateTaskAsync(CreateTaskInput) → Task<TaskInfo>`
- `client.GetTaskAsync(string taskId) → Task<TaskInfo>`
- `client.RunAsync(CreateTaskInput, RunOptions?) → Task<TaskInfo>`
- `TaskInfo`: `TaskId`, `TaskStatus` (1=queued, 2=running, 3=success, 4=failed), `ImageUrl`, `VideoUrl`, `AudioUrl`, `RequestId`, `TaskType`, `ModelId`, `Credits`, `CreatedAt`, `IsDone`, `OutputUrl`.
- Errors come back as `OmniFlashException` with `Code` and `Status` properties.

## Links

- Website & account: [Gemini Omni Flash](https://omniflash.net/)
- API docs: <https://omniflash.net/api-docs>

## License

MIT
