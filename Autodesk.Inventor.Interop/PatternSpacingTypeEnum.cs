// Decompiled with JetBrains decompiler
// Type: Inventor.PatternSpacingTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the pattern spacing type.</summary>
[Guid("587DE241-C961-4F0A-816D-F49ADF0EFF68")]
public enum PatternSpacingTypeEnum
{
  /// <summary>Occurrences separated by specified distance.</summary>
  kDefault = 33537, // 0x00008301
  /// <summary>All occurrences fitted within specified distance.</summary>
  kFitted = 33538, // 0x00008302
  /// <summary>All occurrences fitted within path length.</summary>
  kFitToPathLength = 33539, // 0x00008303
}
