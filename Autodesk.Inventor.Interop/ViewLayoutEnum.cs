// Decompiled with JetBrains decompiler
// Type: Inventor.ViewLayoutEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>View-relative enum.</summary>
[Guid("165EE80C-94D2-467C-9981-F3FBE53D3A1A")]
public enum ViewLayoutEnum
{
  /// <summary>Relative to Top Left corner of view.</summary>
  kTopLeftViewCorner = 41473, // 0x0000A201
  /// <summary>Relative to Top Right corner of view.</summary>
  kTopRightViewCorner = 41474, // 0x0000A202
  /// <summary>Relative to Bottom Left corner of view.</summary>
  kBottomLeftViewCorner = 41475, // 0x0000A203
  /// <summary>Relative to Bottom Right corner of view.</summary>
  kBottomRightViewCorner = 41476, // 0x0000A204
}
