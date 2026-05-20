# Publish `OmniFlash.Sdk` to NuGet

1. Install .NET SDK: `brew install dotnet` (formula version, no sudo).
2. Sign up at <https://www.nuget.org/>.
3. Generate an API key at <https://www.nuget.org/account/apikeys> with `Push` scope and glob `*` for the first push.
4. Pack + push:

```bash
cd dotnet
dotnet pack -c Release
dotnet nuget push bin/Release/OmniFlash.Sdk.0.1.0.nupkg \
  --api-key "$NUGET_API_KEY" \
  --source https://api.nuget.org/v3/index.json \
  --skip-duplicate
```
