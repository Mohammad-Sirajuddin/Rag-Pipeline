// Decompiled with JetBrains decompiler
// Type: Inventor.MemorySavingModeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the memory saving mode during drawing view computations.</summary>
[Guid("A3B91A34-9FC0-4273-8249-36540D9EB309")]
public enum MemorySavingModeEnum
{
  /// <summary>Memory saving mode belong to the application options.</summary>
  kUseApplicationOptionsMemoryMode = 65281, // 0x0000FF01
  /// <summary>Memory conservation should be done for all drawing view computations.</summary>
  kAlwaysSaveMemoryMode = 65282, // 0x0000FF02
  /// <summary>None of drawing view computations should do memory conservation.</summary>
  kNeverSaveMemoryMode = 65283, // 0x0000FF03
}
