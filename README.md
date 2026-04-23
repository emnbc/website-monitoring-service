# Site Monitor App

A WPF-based Windows desktop application for monitoring website availability, response times, and status.

## How to Run (Development)

To run the application locally during development, open the project folder in your terminal and execute:

```bash
dotnet run
```

## How to Build a Production Release

To compile a single, self-contained executable that can be distributed and run on any 64-bit Windows machine (without requiring users to install the .NET 8 SDK or Runtime), use the following command:

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

### Where to find the build
After a successful publish, your standalone `SiteMonitorApp.exe` file will be located at:
`bin\Release\net8.0-windows\win-x64\publish\`

You only need to distribute this single `.exe` file.
