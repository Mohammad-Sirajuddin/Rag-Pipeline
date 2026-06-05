// Decompiled with JetBrains decompiler
// Type: Inventor.PointRenderStyleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the type of rendering to be performed on a point graphics primitive.</summary>
[Guid("43DF1CCE-9F38-4BB0-AB05-2E9EE4A95879")]
public enum PointRenderStyleEnum
{
  /// <summary>Point rendered as an X.</summary>
  kXPointStyle = 20225, // 0x00004F01
  /// <summary>Point rendered as a circular dot.</summary>
  kCirclePointStyle = 20226, // 0x00004F02
  /// <summary>Point rendered as a special dimension circle.</summary>
  kDimCircularPointStyle = 20227, // 0x00004F03
  /// <summary>Point rendered as a filled circle.</summary>
  kFilledCirclePointStyle = 20228, // 0x00004F04
  /// <summary>Point rendered as a special filled circle during selection.</summary>
  kFilledCircleSelectPointStyle = 20229, // 0x00004F05
  /// <summary>Point rendered as a cross.</summary>
  kCrossPointStyle = 20230, // 0x00004F06
  /// <summary>Point rendered as a filled cross.</summary>
  kFilledCrossPointStyle = 20231, // 0x00004F07
  /// <summary>Point rendered as if on a curve.</summary>
  kOnCurvePointStyle = 20232, // 0x00004F08
  /// <summary>Point rendered as a No-Snap point.</summary>
  kNoSnapPointStyle = 20233, // 0x00004F09
  /// <summary>Point rendered as an end-point of an entity.</summary>
  kEndPointStyle = 20234, // 0x00004F0A
  /// <summary>Point rendered as a custom image.</summary>
  kCustomImagePointStyle = 20235, // 0x00004F0B
}
