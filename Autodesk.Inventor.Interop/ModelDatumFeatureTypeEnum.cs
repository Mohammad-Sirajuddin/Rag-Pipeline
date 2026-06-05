// Decompiled with JetBrains decompiler
// Type: Inventor.ModelDatumFeatureTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of model datum feature.</summary>
[Guid("D10CC75F-4853-4120-A1B6-FC14F97B7067")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum ModelDatumFeatureTypeEnum
{
  /// <summary>Simple datum feature based directly on feature.</summary>
  kSimpleDatumFeature = 120577, // 0x0001D701
  /// <summary>Planar datum defined from 3 target points on a feature.</summary>
  kPlane3PointsDatumFeature = 120578, // 0x0001D702
  /// <summary>Planar datum defined from 2 target points on a feature.</summary>
  kPlane2PointsDatumFeature = 120579, // 0x0001D703
  /// <summary>Planar datum defined from 1 target points on a feature.</summary>
  kPlane1PointDatumFeature = 120580, // 0x0001D704
  /// <summary>Axial datum defined from 2 center points on a feature.</summary>
  kAxis2PointsDatumFeature = 120581, // 0x0001D705
  /// <summary>Axial datum defined from 1 center points on a feature.</summary>
  kAxis1PointDatumFeature = 120582, // 0x0001D706
  /// <summary>User defined plane.</summary>
  kUserDefinedPlaneDatumFeature = 120583, // 0x0001D707
  /// <summary>User defined axis.</summary>
  kUserDefinedAxisDatumFeature = 120584, // 0x0001D708
}
