# Messages


Event contracts exchanged by the MML backend services over the message bus.

## Release a new version

1. Increase `Version` in `Messages.csproj` and merge the change into `master`. The workflow creates the GitHub release of this version with the package `WeKoDe.MML.Messages.<version>.nupkg`. Existing releases are kept.
2. Download the package from the [releases](https://github.com/we-kode/mml.messages/releases) and replace the one in the folder `nuget` of `mml.identity` and `mml.media`.
3. Update the version of the `PackageReference` in both repositories.

Versions up to 1.4.0 are available on nuget.org.
