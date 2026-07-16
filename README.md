# JsonFile Demo – Save & Load with style

> _"JSON persistence made simple – one class, no boilerplate."_

[![NuGet Version](https://img.shields.io/nuget/v/MarcusMedina.IO.JsonFile.svg?label=NuGet%20Version&color=blue)](https://www.nuget.org/packages/MarcusMedina.IO.JsonFile)
[![NuGet Downloads](https://img.shields.io/nuget/dt/MarcusMedina.IO.JsonFile.svg?label=Downloads&color=brightgreen)](https://www.nuget.org/packages/MarcusMedina.IO.JsonFile)
[![.NET Target](https://img.shields.io/badge/.NET-10.0-blueviolet?logo=dotnet)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

## About the Demo

This demo shows how to use `MarcusMedina.IO.JsonFile.JsonFile<T>` to persist data:

- **Auto-load** on construction
- **Auto-save** on Dispose
- **Implicit conversion** to your data type
- **Backup files** on every save (`.bak`)

Everything runs automatically — no input required.

---

## Quick Start

### 1. Create the project

```bash
dotnet new console -n JsonFileDemo
cd JsonFileDemo
dotnet add package MarcusMedina.IO.JsonFile --version 4.0.0
```

### 2. Add the demo code

Copy `Program.cs` from this repository.

### 3. Run it

```bash
dotnet run
```

---

## Under the Hood

| Feature   | Implementation                                                                |
|-----------|-------------------------------------------------------------------------------|
| Framework | .NET 10.0                                                                     |
| Library   | [MarcusMedina.IO.JsonFile v4.0.0](https://www.nuget.org/packages/MarcusMedina.IO.JsonFile) |
| Code Style| C# 14, Nullable Enabled                                                       |
| License   | MIT © Marcus Ackre Medina                                                     |

---

## Credits

Created by **Marcus Medina**

> _"Great packages deserve great demos."_
