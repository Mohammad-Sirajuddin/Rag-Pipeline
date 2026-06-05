// Decompiled with JetBrains decompiler
// Type: Inventor.DisplayModeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Type to indicate the kind of rendering on a given View of a Document.</summary>
[Guid("9C88D3AB-C3EB-11D3-B79E-0060B0F159EF")]
public enum DisplayModeEnum
{
  /// <summary>Model displayed in its wireframe representation.</summary>
  kWireframeRendering = 8706, // 0x00002202
  /// <summary>Model displayed such that its hidden edges are displayed as well (in a different line style).</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kHiddenEdgeRendering = 8707, // 0x00002203
  /// <summary>Model displayed such that its hidden edges are displayed as well (in a different line style).</summary>
  kShadedWithHiddenEdgesRendering = 8707, // 0x00002203
  /// <summary>Model displayed in its shaded representation.</summary>
  kShadedRendering = 8708, // 0x00002204
  /// <summary>Model displayed in its realistic representation.</summary>
  kRealisticRendering = 8709, // 0x00002205
  /// <summary>Model displayed in its shaded with edges representation.</summary>
  kShadedWithEdgesRendering = 8710, // 0x00002206
  /// <summary>Model displayed in its wireframe without hidden edges representation.</summary>
  kWireframeNoHiddenEdges = 8711, // 0x00002207
  /// <summary>Model displayed in its wireframe with hidden edges representation.</summary>
  kWireframeWithHiddenEdgesRendering = 8712, // 0x00002208
  /// <summary>Model displayed in its monochrome representation.</summary>
  kMonochromeRendering = 8713, // 0x00002209
  /// <summary>Model displayed in its water color representation.</summary>
  kWatercolorRendering = 8714, // 0x0000220A
  /// <summary>Model displayed in its illustration representation.</summary>
  kIllustrationRendering = 8715, // 0x0000220B
  /// <summary>Model displayed in its technical illustration representation.</summary>
  kTechnicalIllustrationRendering = 8716, // 0x0000220C
}
