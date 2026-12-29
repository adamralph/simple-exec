using static Bullseye.Targets;
using static Targets.Command;

Target("restore", () => RunAsync("dotnet", "restore"));

Target("format", dependsOn: ["restore"], () => RunAsync("dotnet", "format --verify-no-changes --no-restore"));

Target("build", dependsOn: ["restore"], () => RunAsync("dotnet", "build --configuration Release --no-restore"));

Target("test-internal", dependsOn: ["build"], () => RunAsync("dotnet", "test --project ./tests/Tests.Internal --configuration Release --no-build"));

Target("test", dependsOn: ["build"], () => RunAsync("dotnet", "test --project ./tests/Tests --configuration Release --no-build"));

Target("pack", dependsOn: ["build"], () => RunAsync("dotnet", "pack --configuration Release --output artifacts --no-build"));

Target("default", dependsOn: ["format", "test-internal", "test", "pack"]);

await RunTargetsAndExitAsync(args, ex => ex.GetType() == ExitCodeExceptionType);
