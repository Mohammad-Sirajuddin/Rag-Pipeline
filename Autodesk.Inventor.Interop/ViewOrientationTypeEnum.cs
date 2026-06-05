// Decompiled with JetBrains decompiler
// Type: Inventor.ViewOrientationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>View Orientation Type.</summary>
[Guid("D88801EC-263B-11D4-B7A8-0060B0F159EF")]
public enum ViewOrientationTypeEnum
{
  /// <summary>Specifies the default setting to use. Inquiry methods/properties always return the more strongly typed values.</summary>
  kDefaultViewOrientation = 10753, // 0x00002A01
  /// <summary>Top View.</summary>
  kTopViewOrientation = 10754, // 0x00002A02
  /// <summary>Right View.</summary>
  kRightViewOrientation = 10755, // 0x00002A03
  /// <summary>Back View.</summary>
  kBackViewOrientation = 10756, // 0x00002A04
  /// <summary>Bottom View.</summary>
  kBottomViewOrientation = 10757, // 0x00002A05
  /// <summary>Left View.</summary>
  kLeftViewOrientation = 10758, // 0x00002A06
  /// <summary>Isometric -- Top Right View.</summary>
  kIsoTopRightViewOrientation = 10759, // 0x00002A07
  /// <summary>Isometric -- Top Left View.</summary>
  kIsoTopLeftViewOrientation = 10760, // 0x00002A08
  /// <summary>Isometric -- Bottom Right View.</summary>
  kIsoBottomRightViewOrientation = 10761, // 0x00002A09
  /// <summary>Isometric -- Bottom Left View.</summary>
  kIsoBottomLeftViewOrientation = 10762, // 0x00002A0A
  /// <summary>Arbitrary View.</summary>
  kArbitraryViewOrientation = 10763, // 0x00002A0B
  /// <summary>Front View.</summary>
  kFrontViewOrientation = 10764, // 0x00002A0C
  /// <summary>Current View.</summary>
  kCurrentViewOrientation = 10765, // 0x00002A0D
  /// <summary>Saved camera View.</summary>
  kSavedCameraViewOrientation = 10766, // 0x00002A0E
  /// <summary>Sheet metal flat pattern pivot right.</summary>
  kFlatPivotRightViewOrientation = 10767, // 0x00002A0F
  /// <summary>Sheet metal flat pattern pivot left.</summary>
  kFlatPivotLeftViewOrientation = 10768, // 0x00002A10
  /// <summary>Sheet metal flat pattern pivot 180 degrees.</summary>
  kFlatPivot180ViewOrientation = 10769, // 0x00002A11
  /// <summary>Sheet metal flat pattern backside.</summary>
  kFlatBacksideViewOrientation = 10770, // 0x00002A12
  /// <summary>Sheet metal flat pattern backside pivot right.</summary>
  kFlatBacksidePivotRightViewOrientation = 10771, // 0x00002A13
  /// <summary>Sheet metal flat pattern backside pivot left.</summary>
  kFlatBacksidePivotLeftViewOrientation = 10772, // 0x00002A14
  /// <summary>Sheet metal flat pattern backside pivot 180 degrees.</summary>
  kFlatBacksidePivot180ViewOrientation = 10773, // 0x00002A15
}
