// Decompiled with JetBrains decompiler
// Type: Inventor.FrontViewPlaneEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the viewing plane to use as front view.</summary>
[Guid("4629A44C-698B-45B4-8B5D-4A5DD7F203D9")]
public enum FrontViewPlaneEnum
{
  /// <summary>XY plane.</summary>
  kFrontViewXYPlane = 80385, // 0x00013A01
  /// <summary>YZ plane.</summary>
  kFrontViewYZPlane = 80386, // 0x00013A02
  /// <summary>XZ plane.</summary>
  kFrontViewXZPlane = 80387, // 0x00013A03
  /// <summary>Front view orientation settings from the model document.</summary>
  kFrontViewFromModel = 80388, // 0x00013A04
}
