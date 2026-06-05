// Decompiled with JetBrains decompiler
// Type: Inventor.DSJointTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Type of DS Joint.</summary>
[Guid("18FB05D0-158E-4C0C-976C-108EBDEF5691")]
public enum DSJointTypeEnum
{
  /// <summary>Welding - DS Joint.</summary>
  kDSJointTypeRigidity = 92929, // 0x00016B01
  /// <summary>Spatial - DS Joint.</summary>
  kDSJointTypeSpatial = 92930, // 0x00016B02
  /// <summary>Point-Plane - DS Joint.</summary>
  kDSJointTypePointPlane = 92931, // 0x00016B03
  /// <summary>Line-Plane - DS Joint.</summary>
  kDSJointTypeLinePlane = 92932, // 0x00016B04
  /// <summary>Point-Line - DS Joint.</summary>
  kDSJointTypePointLine = 92933, // 0x00016B05
  /// <summary>Planar - DS Joint.</summary>
  kDSJointTypePlanar3D = 92934, // 0x00016B06
  /// <summary>Spherical - DS Joint.</summary>
  kDSJointTypeSpherical = 92935, // 0x00016B07
  /// <summary>Point-Plane - DS Joint.</summary>
  kDSJointTypePointPlaneInv = 92936, // 0x00016B08
  /// <summary>Point-Line - DS Joint.</summary>
  kDSJointTypePointLineInv = 92937, // 0x00016B09
  /// <summary>Line-Plane - DS Joint.</summary>
  kDSJointTypeLinePlaneInv = 92938, // 0x00016B0A
  /// <summary>Cylindrical - DS Joint.</summary>
  kDSJointTypeCylindrical = 92939, // 0x00016B0B
  /// <summary>Revolution - DS Joint.</summary>
  kDSJointTypePivot = 92940, // 0x00016B0C
  /// <summary>Prismatic - DS Joint.</summary>
  kDSJointTypePrismatic = 92941, // 0x00016B0D
  /// <summary>Undefined - DS Joint.</summary>
  kDSJointTypeUndefined = 92942, // 0x00016B0E
  /// <summary>Rolling Cylinder on Plane 2C - DS Joint.</summary>
  kDSJointTypeRollDiscLine2C = 92943, // 0x00016B0F
  /// <summary>Rolling Cylinder on Cylinder 2C - DS Joint.</summary>
  kDSJointTypeRollDiscOnDisc2C = 92944, // 0x00016B10
  /// <summary>Rolling Cylinder in Cylinder 2C - DS Joint.</summary>
  kDSJointTypeRollDiscInDisc2C = 92945, // 0x00016B11
  /// <summary>Screw - DS Joint.</summary>
  kDSJointTypeHeliScrew1C = 92946, // 0x00016B12
  /// <summary>Belt - DS Joint.</summary>
  kDSJointTypeBelt1C = 92947, // 0x00016B13
  /// <summary>Rolling Cylinder on Cylinder - DS Joint.</summary>
  kDSJointTypeRollDiscOnDisc1C = 92948, // 0x00016B14
  /// <summary>Rolling Cylinder in Cylinder - DS Joint.</summary>
  kDSJointTypeRollDiscInDisc1C = 92949, // 0x00016B15
  /// <summary>Rolling Cone on Plane - DS Joint.</summary>
  kDSJointTypeRollConeOnPlane1C = 92950, // 0x00016B16
  /// <summary>Rolling Cone on Cone - DS Joint.</summary>
  kDSJointTypeRollConeOnCone1C = 92951, // 0x00016B17
  /// <summary>Rolling Cone in Cone - DS Joint.</summary>
  kDSJointTypeRollConeInCone1C = 92952, // 0x00016B18
  /// <summary>Rolling Cylinder on Plane - DS Joint.</summary>
  kDSJointTypeRollDiscLine1C = 92953, // 0x00016B19
  /// <summary>Sliding Cylinder in Cylinder - DS Joint.</summary>
  kDSJointTypeSlidDiscInDisc1C = 92954, // 0x00016B1A
  /// <summary>Sliding Cylinder On Cylinder - DS Joint.</summary>
  kDSJointTypeSlidDiscOnDisc1C = 92955, // 0x00016B1B
  /// <summary>Sliding Cylinder On Line1C - DS Joint.</summary>
  kDSJointTypeSlidDiscLine1C = 92956, // 0x00016B1C
  /// <summary>Sliding Point Cylinder - DS Joint.</summary>
  kDSJointTypeSlidPointDisk1C = 92957, // 0x00016B1D
  /// <summary>Screw - DS Joint.</summary>
  kDSJointTypeHeliCouple = 92958, // 0x00016B1E
  /// <summary>Worm Gear - DS Joint.</summary>
  kDSJointTypeWormGearCouple = 92959, // 0x00016B1F
  /// <summary>Sliding Point Curve - DS Joint.</summary>
  kDSJointTypeSlidPointCurve1C = 92960, // 0x00016B20
  /// <summary>Rolling Cylinder Curve - DS Joint.</summary>
  kDSJointTypeRollDiskCurve2C = 92961, // 0x00016B21
  /// <summary>Sliding Cylinder Curve - DS Joint.</summary>
  kDSJointTypeSlidDiscCurve1C = 92962, // 0x00016B22
  /// <summary>2D Contact Point Line - DS Joint.</summary>
  kDSJointTypePointLineJct = 92963, // 0x00016B23
  /// <summary>2D Contact Disc Line - DS Joint.</summary>
  kDSJointTypeDiscLineJct = 92964, // 0x00016B24
  /// <summary>2D Contact Disc on Disc - DS Joint.</summary>
  kDSJointTypeDiscOnDiscJct = 92965, // 0x00016B25
  /// <summary>2D Contact Point On Disc - DS Joint.</summary>
  kDSJointTypePointOnDiscJct = 92966, // 0x00016B26
  /// <summary>2D Contact Disc in Disc - DS Joint.</summary>
  kDSJointTypeDiscInDiscJct = 92967, // 0x00016B27
  /// <summary>2D Contact Point in Disc - DS Joint.</summary>
  kDSJointTypePointInDiscJct = 92968, // 0x00016B28
  /// <summary>2D Contact Point Segment - DS Joint.</summary>
  kDSJointTypePointSegmentJct = 92969, // 0x00016B29
  /// <summary>2D Contact Disc Segment - DS Joint.</summary>
  kDSJointTypeDiscSegmentJct = 92970, // 0x00016B2A
  /// <summary>2D Contact - DS Joint.</summary>
  kDSJointTypeCurveCurveJct = 92971, // 0x00016B2B
  /// <summary>Constact 3D Sphere Plane - DS Joint.</summary>
  kDSJointType3DSpherePlane = 92972, // 0x00016B2C
  /// <summary>Constact 3D Sphere on Sphere - DS Joint.</summary>
  kDSJointType3DSphereOnSphere = 92973, // 0x00016B2D
  /// <summary>Constact 3D Sphere in Sphere - DS Joint.</summary>
  kDSJointType3DSphereInSphere = 92974, // 0x00016B2E
  /// <summary>Constact 3D Sphere on Cylinder - DS Joint.</summary>
  kDSJointType3DSphereOnCyl = 92975, // 0x00016B2F
  /// <summary>Constact 3D Sphere in Cylinder - DS Joint.</summary>
  kDSJointType3DSphereInCyl = 92976, // 0x00016B30
  /// <summary>Constact 3D Point Plane - DS Joint.</summary>
  kDSJointType3DPointPlane = 92977, // 0x00016B31
  /// <summary>Constact 3D Point on Sphere - DS Joint.</summary>
  kDSJointType3DPointOnSphere = 92978, // 0x00016B32
  /// <summary>Constact 3D Point in Sphere - DS Joint.</summary>
  kDSJointType3DPointInSphere = 92979, // 0x00016B33
  /// <summary>Constact 3D Point on Cylinder - DS Joint.</summary>
  kDSJointType3DPointOnCyl = 92980, // 0x00016B34
  /// <summary>Constact 3D Point in Cylinder - DS Joint.</summary>
  kDSJointType3DPointInCyl = 92981, // 0x00016B35
  /// <summary>Constact 3D - DS Joint.</summary>
  kDSJointTypeImpact3D = 92982, // 0x00016B36
  /// <summary>Spring - Damper - Jack - DS Joint.</summary>
  kDSJointTypeAcuator = 92983, // 0x00016B37
}
