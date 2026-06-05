// Decompiled with JetBrains decompiler
// Type: Inventor.CornerTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the constants used to specify the seam type used in a corner feature.</summary>
[Guid("C123EC03-CA18-4AE2-B072-D3358784442C")]
public enum CornerTypeEnum
{
  /// <summary>Corner no overlap corner type.</summary>
  kCornerOverlap = 76033, // 0x00012901
  /// <summary>Corner overlap corner type.</summary>
  kCornerNoOverlap = 76034, // 0x00012902
  /// <summary>Corner reverse overlap corner type.</summary>
  kCornerReverseOverlap = 76035, // 0x00012903
}
