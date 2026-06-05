// Decompiled with JetBrains decompiler
// Type: Inventor.PatternPositioningMethodEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the pattern spacing type.</summary>
[Guid("338F13C7-028E-45DA-A4A1-F9F2B94D9486")]
public enum PatternPositioningMethodEnum
{
  /// <summary>All occurrences fitted within specified angle.</summary>
  kFittedPositioningMethod = 113409, // 0x0001BB01
  /// <summary>Occurrences separated by increment specified angle.</summary>
  kIncrementalPositioningMethod = 113410, // 0x0001BB02
}
