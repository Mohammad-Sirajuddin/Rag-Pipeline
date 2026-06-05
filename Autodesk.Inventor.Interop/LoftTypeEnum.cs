// Decompiled with JetBrains decompiler
// Type: Inventor.LoftTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of loft feature.</summary>
[Guid("B6B5F55A-D2A1-4B96-A022-830865255CBF")]
public enum LoftTypeEnum
{
  /// <summary>Regular Loft.</summary>
  kRegularLoft = 60929, // 0x0000EE01
  /// <summary>Loft with Rails.</summary>
  kLoftWithRails = 60930, // 0x0000EE02
  /// <summary>Loft with Centerline.</summary>
  kLoftWithCenterline = 60931, // 0x0000EE03
  /// <summary>Loft with a Centerline and Area-Graph Sections.</summary>
  kLoftWithAreaGraphSections = 60932, // 0x0000EE04
}
