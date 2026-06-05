// Decompiled with JetBrains decompiler
// Type: Inventor.OffsetCornerClosureTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>OffsetCornerClosure Types.</summary>
[Guid("516C1EE5-5B3C-419D-9AC4-4EA452D07FB4")]
public enum OffsetCornerClosureTypeEnum
{
  /// <summary>Circular arcs are attached tangentially to the offset edges so that gaps are replaced by rounded corners.</summary>
  kCircularCornerClosure = 96257, // 0x00017801
  /// <summary>Linear extensions are attached tangentially to offset edges where there is a gap.</summary>
  kLinearCornerClosure = 96258, // 0x00017802
  /// <summary>Offset edges are extended smoothly where there is a gap, with the extension depending on the curve type.</summary>
  kExtendCornerClosure = 96259, // 0x00017803
}
