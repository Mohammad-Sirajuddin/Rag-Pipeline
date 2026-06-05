// Decompiled with JetBrains decompiler
// Type: Inventor.CenterlineTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of centerline.</summary>
[Guid("271A7B10-715C-44CA-ACA5-79DA957D4DE8")]
public enum CenterlineTypeEnum
{
  /// <summary>Regular centerline.</summary>
  kRegularCenterlineType = 62977, // 0x0000F601
  /// <summary>Bisector centerline.</summary>
  kBisectorCenterlineType = 62978, // 0x0000F602
  /// <summary>Centerline is associated with a model work feature.</summary>
  kWorkFeatureCenterlineType = 62979, // 0x0000F603
  /// <summary>Centerline belongs to a centered pattern.</summary>
  kCenteredPatternCenterlineType = 62980, // 0x0000F604
}
