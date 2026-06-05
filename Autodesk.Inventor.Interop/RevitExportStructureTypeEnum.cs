// Decompiled with JetBrains decompiler
// Type: Inventor.RevitExportStructureTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying what Revit export structure type is used.</summary>
[Guid("BBAA5878-38AD-4C60-BD19-1F3C208A06B7")]
public enum RevitExportStructureTypeEnum
{
  /// <summary>Everything structured as a single Revit element.</summary>
  kAllInOneElementStructure = 119041, // 0x0001D101
  /// <summary>Top level components as Revit elements.</summary>
  kEachTopLevelComponentStructure = 119042, // 0x0001D102
}
