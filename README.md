# Tool for trace
https://github.com/dotnet/diagnostics/blob/main/documentation/dotnet-trace-instructions.md
`dotnet-trace`

## Goal
IEnumerate sync vs async GetAll(). Does IEnumerate blocks the current Task? POC

## Links
dotnet guide of TodoApp https://learn.microsoft.com/en-us/aspnet/core/tutorials/min-web-api?view=aspnetcore-10.0&tabs=visual-studio-code

```sh
# get list of .net PIDs
dotnet-trace ps

# process PID
dotnet-trace collect --process-id <PID> --providers Microsoft-Windows-DotNETRuntime --output trace.nettrace
```
