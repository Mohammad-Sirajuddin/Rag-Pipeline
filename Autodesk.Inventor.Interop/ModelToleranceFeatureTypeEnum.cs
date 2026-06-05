// Decompiled with JetBrains decompiler
// Type: Inventor.ModelToleranceFeatureTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of model tolerance feature.</summary>
[Guid("0FB6F3B4-0394-4D27-B437-3029E1D224D8")]
public enum ModelToleranceFeatureTypeEnum
{
  /// <summary>Unknown.</summary>
  kUnknownToleranceFeature = 112897, // 0x0001B901
  /// <summary>Planar Surface.</summary>
  kPlaneToleranceFeature = 112898, // 0x0001B902
  /// <summary>Cylindrical Surface.</summary>
  kCylinderToleranceFeature = 112899, // 0x0001B903
  /// <summary>Point.</summary>
  kPointToleranceFeature = 112900, // 0x0001B904
  /// <summary>Torus.</summary>
  kTorusToleranceFeature = 112901, // 0x0001B905
  /// <summary>Line.</summary>
  kLineToleranceFeature = 112902, // 0x0001B906
  /// <summary>Arc.</summary>
  kArcToleranceFeature = 112903, // 0x0001B907
  /// <summary>Cone.</summary>
  kConeToleranceFeature = 112904, // 0x0001B908
  /// <summary>Revolved Surface.</summary>
  kRevolvedToleranceFeature = 112905, // 0x0001B909
  /// <summary>Extruded Surface.</summary>
  kPrismToleranceFeature = 112906, // 0x0001B90A
  /// <summary>General Surface.</summary>
  kSurfaceToleranceFeature = 112907, // 0x0001B90B
  /// <summary>Curve.</summary>
  kCurveToleranceFeature = 112908, // 0x0001B90C
  /// <summary>Pipe.</summary>
  kPipeToleranceFeature = 112909, // 0x0001B90D
  /// <summary>Slab.</summary>
  kWidthToleranceFeature = 112910, // 0x0001B90E
  /// <summary>Tabslot.</summary>
  kTabslotToleranceFeature = 112911, // 0x0001B90F
  /// <summary>Square.</summary>
  kSquareToleranceFeature = 112912, // 0x0001B910
  /// <summary>Sphere.</summary>
  kSphereToleranceFeature = 112913, // 0x0001B911
  /// <summary>Drafted Width.</summary>
  kDraftedWidthToleranceFeature = 112914, // 0x0001B912
  /// <summary>Drafted Square.</summary>
  kDraftedSquareToleranceFeature = 112915, // 0x0001B913
  /// <summary>Drafted Tabslot.</summary>
  kDraftedTabslotToleranceFeature = 112916, // 0x0001B914
  /// <summary>Shaft.</summary>
  kShaftToleranceFeature = 112917, // 0x0001B915
  /// <summary>Hole.</summary>
  kHoleToleranceFeature = 112918, // 0x0001B916
  /// <summary>Drafted Shaft.</summary>
  kDraftedShaftToleranceFeature = 112919, // 0x0001B917
  /// <summary>Drafted Hole.</summary>
  kDraftedHoleToleranceFeature = 112920, // 0x0001B918
  /// <summary>Slotted Hole.</summary>
  kSlottedHoleToleranceFeature = 112921, // 0x0001B919
  /// <summary>Drafted Slotted Hole.</summary>
  kDraftedSlottedHoleToleranceFeature = 112922, // 0x0001B91A
  /// <summary>Ball.</summary>
  kBallToleranceFeature = 112923, // 0x0001B91B
  /// <summary>Socket.</summary>
  kSocketToleranceFeature = 112924, // 0x0001B91C
  /// <summary>Slot.</summary>
  kSlotToleranceFeature = 112925, // 0x0001B91D
  /// <summary>Drafted Slot.</summary>
  kDraftedSlotToleranceFeature = 112926, // 0x0001B91E
  /// <summary>Chamfer.</summary>
  kChamferToleranceFeature = 112927, // 0x0001B91F
  /// <summary>PlanarGroup.</summary>
  kPlanarGroupToleranceFeature = 112928, // 0x0001B920
  /// <summary>Cylindrical Group.</summary>
  kCylindricalGroupToleranceFeature = 112929, // 0x0001B921
  /// <summary>Extruded Group.</summary>
  kExtrudedGroupToleranceFeature = 112930, // 0x0001B922
  /// <summary>Revolved Group.</summary>
  kRevolvedGroupToleranceFeature = 112931, // 0x0001B923
  /// <summary>General Group.</summary>
  kGeneralGroupToleranceFeature = 112932, // 0x0001B924
  /// <summary>Linear Pattern.</summary>
  kLinearPatternToleranceFeature = 112933, // 0x0001B925
  /// <summary>Polar Pattern.</summary>
  kPolarPatternToleranceFeature = 112934, // 0x0001B926
  /// <summary>Radial Pattern.</summary>
  kRadialPatternToleranceFeature = 112935, // 0x0001B927
  /// <summary>Blind Hole.</summary>
  kBlindHoleToleranceFeature = 112936, // 0x0001B928
  /// <summary>Drilled Hole.</summary>
  kDrilledHoleToleranceFeature = 112937, // 0x0001B929
  /// <summary>Multi Element Hole.</summary>
  kMultiElementHoleToleranceFeature = 112938, // 0x0001B92A
  /// <summary>Coplanar Group.</summary>
  kCoplanarGroupToleranceFeature = 112939, // 0x0001B92B
  /// <summary>Cocylindrical Group.</summary>
  kCocylindricalGroupToleranceFeature = 112940, // 0x0001B92C
  /// <summary>Opposed Cylinders.</summary>
  kOpposedCylindersToleranceFeature = 112941, // 0x0001B92D
  /// <summary>Opposed Cones.</summary>
  kOpposedConesToleranceFeature = 112942, // 0x0001B92E
  /// <summary>Counterbore.</summary>
  kCounterboreToleranceFeature = 112943, // 0x0001B92F
  /// <summary>Countersink.</summary>
  kCountersinkToleranceFeature = 112944, // 0x0001B930
  /// <summary>Thru Thread.</summary>
  kThruThreadToleranceFeature = 112945, // 0x0001B931
  /// <summary>Blind Thread.</summary>
  kBlindThreadToleranceFeature = 112946, // 0x0001B932
  /// <summary>Split Draft Shaft.</summary>
  kSplitDraftShaftToleranceFeature = 112947, // 0x0001B933
  /// <summary>Split Draft Hole.</summary>
  kSplitDraftHoleToleranceFeature = 112948, // 0x0001B934
  /// <summary>Split Draft Slab.</summary>
  kSplitDraftSlabToleranceFeature = 112949, // 0x0001B935
  /// <summary>Split Draft Slot.</summary>
  kSplitDraftSlotToleranceFeature = 112950, // 0x0001B936
  /// <summary>Split Draft Slotted Hole.</summary>
  kSplitDraftSlottedHoleToleranceFeature = 112951, // 0x0001B937
  /// <summary>Bend Surface.</summary>
  kBendSurfaceToleranceFeature = 112952, // 0x0001B938
  /// <summary>Rolled Surface.</summary>
  kRolledSurfaceToleranceFeature = 112953, // 0x0001B939
  /// <summary>Sheet Metal Wall.</summary>
  kSMWallToleranceFeature = 112954, // 0x0001B93A
  /// <summary>Sheet Metal Spherical Pair.</summary>
  kSMPairSphericalToleranceFeature = 112955, // 0x0001B93B
  /// <summary>Sheet Metal Axial Pair.</summary>
  kSMPairAxialToleranceFeature = 112956, // 0x0001B93C
  /// <summary>Sheet Metal Planar Pair.</summary>
  kSMPairPlanarToleranceFeature = 112957, // 0x0001B93D
  /// <summary>Sheet Metal Anchored Axial Pair.</summary>
  kSMPairAnchoredAxialToleranceFeature = 112958, // 0x0001B93E
  /// <summary>Sheet Metal Prismatic Pair.</summary>
  kSMPairPrismaticToleranceFeature = 112959, // 0x0001B93F
  /// <summary>Sheet Metal Asymmetric Pair.</summary>
  kSMPairAsymmetricToleranceFeature = 112960, // 0x0001B940
  /// <summary>Coaxial Axes.</summary>
  kCoaxialAxesToleranceFeature = 112961, // 0x0001B941
  /// <summary>Parallel Axes.</summary>
  kParallelAxesToleranceFeature = 112962, // 0x0001B942
  /// <summary>Non-parallel Axes.</summary>
  kNonParallelAxesToleranceFeature = 112963, // 0x0001B943
  /// <summary>Parallel Midplanes.</summary>
  kParallelMidPlanesToleranceFeature = 112964, // 0x0001B944
  /// <summary>Non-parallel Midplanes.</summary>
  kNonParallelMidPlanesToleranceFeature = 112965, // 0x0001B945
}
