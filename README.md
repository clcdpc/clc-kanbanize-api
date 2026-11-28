# Clc.Kanbanize.Api

A .NET 10 client for the Kanbanize REST API. Pass the service URL and API key to `KanbanizeApiClient`. If card creation requires a separate key, supply the optional third constructor argument or set `KanbanizeApiClientSettings.CardCreateApiKey`. A blank creation key uses the primary key.

## Build and test

```sh
dotnet test tests/Clc.Kanbanize.Api.Tests.csproj -c Release
dotnet pack src/Clc.Kanbanize.Api.csproj -c Release --no-build -o artifacts
```

## Publish to NuGet

Pull requests and pushes to `master` run the tests and pack the library. A pushed version tag, such as `v2.0.0`, publishes the tested package and symbols after the workflow verifies that the tag matches the package version in the project file.

For the first release, create the `nuget-production` environment in the GitHub repository. In the `mfields` NuGet account, add a trusted publishing policy for that GitHub owner and repository, workflow filename `build-test-publish.yaml`, and environment `nuget-production`. The publish job exchanges a GitHub OIDC token for a short-lived NuGet key. [NuGet trusted publishing setup](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)

To release, commit the intended version and release notes to `master`, tag that commit with `v` followed by the package version, and push that tag to GitHub.

## License

Licensed under the GNU General Public License, version 3 only (`GPL-3.0-only`). See [LICENSE](LICENSE).
