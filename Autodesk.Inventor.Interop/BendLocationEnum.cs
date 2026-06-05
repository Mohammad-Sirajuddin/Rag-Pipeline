// Decompiled with JetBrains decompiler
// Type: Inventor.BendLocationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the constants used to specify the types bend locations.</summary>
[Guid("41096B13-25F9-4E0E-B4B7-57C96863355F")]
public enum BendLocationEnum
{
  /// <summary>Centerline of bend.</summary>
  kCenterlineOfBend = 75777, // 0x00012801
  /// <summary>End of bend.</summary>
  kStartOfBend = 75778, // 0x00012802
  /// <summary>Start of bend.</summary>
  kEndOfBend = 75779, // 0x00012803
}
