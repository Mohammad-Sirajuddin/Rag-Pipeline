// Decompiled with JetBrains decompiler
// Type: Inventor.StyleSourceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Render style source type.</summary>
[Guid("D44F632A-D751-4DF6-87D9-C0B6DF38BB56")]
public enum StyleSourceTypeEnum
{
  /// <summary>The render style of the containing part.</summary>
  kPartRenderStyle = 37121, // 0x00009101
  /// <summary>The render style of the containing feature.</summary>
  kFeatureRenderStyle = 37122, // 0x00009102
  /// <summary>A render style override.</summary>
  kOverrideRenderStyle = 37123, // 0x00009103
  /// <summary>The render style of Weld Breads.</summary>
  kWeldBeadRenderStyle = 37124, // 0x00009104
  /// <summary>The render style of the body.</summary>
  kBodyRenderStyle = 37125, // 0x00009105
}
