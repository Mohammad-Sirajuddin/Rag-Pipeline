// Decompiled with JetBrains decompiler
// Type: Inventor.PageOrientationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Page Orientation style.</summary>
[Guid("D88801EB-263B-11D4-B7A8-0060B0F159EF")]
public enum PageOrientationTypeEnum
{
  /// <summary>Specifies the default setting. The more strongly typed value is returned in a query.</summary>
  kDefaultPageOrientation = 10241, // 0x00002801
  /// <summary>Page is oriented as a Landscape.</summary>
  kLandscapePageOrientation = 10242, // 0x00002802
  /// <summary>Page is oriented as a Portrait.</summary>
  kPortraitPageOrientation = 10243, // 0x00002803
}
