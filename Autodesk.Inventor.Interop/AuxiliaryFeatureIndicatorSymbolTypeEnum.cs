// Decompiled with JetBrains decompiler
// Type: Inventor.AuxiliaryFeatureIndicatorSymbolTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum specifying the types of auxiliary feature indicator symbol.</summary>
[Guid("E6BAD46C-DE48-4234-B03D-43C2AFDF9B61")]
public enum AuxiliaryFeatureIndicatorSymbolTypeEnum
{
  /// <summary>None indicator.</summary>
  kNoneIndicator = 121601, // 0x0001DB01
  /// <summary>Intersection plane indicator.</summary>
  kIntersectionPlaneIndicator = 121602, // 0x0001DB02
  /// <summary>Orientation plane indicator.</summary>
  kOrientationPlaneIndicator = 121603, // 0x0001DB03
  /// <summary>Collection plane indicator.</summary>
  kCollectionPlaneIndicator = 121604, // 0x0001DB04
  /// <summary>Direction feature indicator.</summary>
  kDirectionFeatureIndicator = 121605, // 0x0001DB05
}
