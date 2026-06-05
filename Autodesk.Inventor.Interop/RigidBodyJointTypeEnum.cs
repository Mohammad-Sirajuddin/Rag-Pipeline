// Decompiled with JetBrains decompiler
// Type: Inventor.RigidBodyJointTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants used to specify the type of joint used between two rigid bodies.</summary>
[Guid("3F5D0302-506A-4CA7-9A1C-0BBFBC7684AA")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum RigidBodyJointTypeEnum
{
  /// <summary>AngleVectorVectorJoint.</summary>
  kAngleVectorVectorJoint = 68097, // 0x00010A01
  /// <summary>MatePointPointJoint.</summary>
  kMatePointPointJoint = 68098, // 0x00010A02
  /// <summary>MatePointLineJoint.</summary>
  kMatePointLineJoint = 68099, // 0x00010A03
  /// <summary>MateLineLineJoint.</summary>
  kMateLineLineJoint = 68100, // 0x00010A04
  /// <summary>MateCylinderCylinderJoint.</summary>
  kMateCylinderCylinderJoint = 68101, // 0x00010A05
  /// <summary>MateSphereSphereJoint.</summary>
  kMateSphereSphereJoint = 68102, // 0x00010A06
  /// <summary>MateSphereConeJoint.</summary>
  kMateSphereConeJoint = 68103, // 0x00010A07
  /// <summary>MateConeConeJoint.</summary>
  kMateConeConeJoint = 68104, // 0x00010A08
  /// <summary>MatePointCurveJoint.</summary>
  kMatePointCurveJoint = 68105, // 0x00010A09
  /// <summary>MatePointCircleJoint.</summary>
  kMatePointCircleJoint = 68106, // 0x00010A0A
  /// <summary>MatePointSurfaceJoint.</summary>
  kMatePointSurfaceJoint = 68107, // 0x00010A0B
  /// <summary>MateCurveCurveJoint.</summary>
  kMateCurveCurveJoint = 68108, // 0x00010A0C
  /// <summary>ConCentricCircleCircleJoint.</summary>
  kConCentricCircleCircleJoint = 68109, // 0x00010A0D
  /// <summary>DistancePointPointJoint.</summary>
  kDistancePointPointJoint = 68110, // 0x00010A0E
  /// <summary>DistancePointLineJoint.</summary>
  kDistancePointLineJoint = 68111, // 0x00010A0F
  /// <summary>DistancePointPlaneJoint.</summary>
  kDistancePointPlaneJoint = 68112, // 0x00010A10
  /// <summary>DistanceLineLineJoint.</summary>
  kDistanceLineLineJoint = 68113, // 0x00010A11
  /// <summary>DistanceLinePlaneJoint.</summary>
  kDistanceLinePlaneJoint = 68114, // 0x00010A12
  /// <summary>DistancePlanePlaneJoint.</summary>
  kDistancePlanePlaneJoint = 68115, // 0x00010A13
  /// <summary>EqualDistancePointPlaneJoint.</summary>
  kEqualDistancePointPlaneJoint = 68116, // 0x00010A14
  /// <summary>EqualDistancePlanePlaneJoint.</summary>
  kEqualDistancePlanePlaneJoint = 68117, // 0x00010A15
  /// <summary>TangentPlaneCylinderJoint.</summary>
  kTangentPlaneCylinderJoint = 68118, // 0x00010A16
  /// <summary>TangentCylinderCylinderJoint.</summary>
  kTangentCylinderCylinderJoint = 68119, // 0x00010A17
  /// <summary>TangentCylinderSphereJoint.</summary>
  kTangentCylinderSphereJoint = 68120, // 0x00010A18
  /// <summary>TangentSphereSphereJoint.</summary>
  kTangentSphereSphereJoint = 68121, // 0x00010A19
  /// <summary>TangentPlaneConeJoint.</summary>
  kTangentPlaneConeJoint = 68122, // 0x00010A1A
  /// <summary>TangentCylinderConeJoint.</summary>
  kTangentCylinderConeJoint = 68123, // 0x00010A1B
  /// <summary>TangentSphereConeJoint.</summary>
  kTangentSphereConeJoint = 68124, // 0x00010A1C
  /// <summary>TangentConeConeJoint.</summary>
  kTangentConeConeJoint = 68125, // 0x00010A1D
  /// <summary>TangentPlaneCircleJoint.</summary>
  kTangentPlaneCircleJoint = 68126, // 0x00010A1E
  /// <summary>TangentCircleCylinderJoint.</summary>
  kTangentCircleCylinderJoint = 68127, // 0x00010A1F
  /// <summary>TangentLineCylinderJoint.</summary>
  kTangentLineCylinderJoint = 68128, // 0x00010A20
  /// <summary>TangentCircleCircleJoint.</summary>
  kTangentCircleCircleJoint = 68129, // 0x00010A21
  /// <summary>TangentLineSphereJoint.</summary>
  kTangentLineSphereJoint = 68130, // 0x00010A22
  /// <summary>TangentLineCircleJoint.</summary>
  kTangentLineCircleJoint = 68131, // 0x00010A23
  /// <summary>TangentCurveSurfaceJoint.</summary>
  kTangentCurveSurfaceJoint = 68132, // 0x00010A24
  /// <summary>TangentSurfaceSurfaceJoint.</summary>
  kTangentSurfaceSurfaceJoint = 68133, // 0x00010A25
  /// <summary>PerpendicularCurveSurfaceJoint.</summary>
  kPerpendicularCurveSurfaceJoint = 68134, // 0x00010A26
  /// <summary>TranslationalJoint.</summary>
  kTranslationalJoint = 68135, // 0x00010A27
  /// <summary>RevoluteJoint.</summary>
  kRevoluteJoint = 68136, // 0x00010A28
  /// <summary>TransitionalJoint.</summary>
  kTransitionalJoint = 68137, // 0x00010A29
  /// <summary>GearJoint.</summary>
  kGearJoint = 68138, // 0x00010A2A
  /// <summary>WireframeWireframeJoint.</summary>
  kWireframeWireframeJoint = 68139, // 0x00010A2B
  /// <summary>WeldJoint.</summary>
  kWeldJoint = 68140, // 0x00010A2C
  /// <summary>UniversalJoint.</summary>
  kUniversalJoint = 68141, // 0x00010A2D
  /// <summary>SymmetricPointPointPlaneJoint.</summary>
  kSymmetricPointPointPlaneJoint = 68142, // 0x00010A2E
  /// <summary>SymmetricVectorVectorPlaneJoint.</summary>
  kSymmetricVectorVectorPlaneJoint = 68143, // 0x00010A2F
  /// <summary>SymmetricPlanePlanePlaneJoint.</summary>
  kSymmetricPlanePlanePlaneJoint = 68144, // 0x00010A30
  /// <summary>SymmetricLineLinePlaneJoint.</summary>
  kSymmetricLineLinePlaneJoint = 68145, // 0x00010A31
  /// <summary>SymmetricPointPointLineJoint.</summary>
  kSymmetricPointPointLineJoint = 68146, // 0x00010A32
  /// <summary>SymmetricLineLineLineJoint.</summary>
  kSymmetricLineLineLineJoint = 68147, // 0x00010A33
  /// <summary>SymmetricCircleCircleLineJoint.</summary>
  kSymmetricCircleCircleLineJoint = 68148, // 0x00010A34
  /// <summary>SymmetricEllipseEllipseLineJoint.</summary>
  kSymmetricEllipseEllipseLineJoint = 68149, // 0x00010A35
  /// <summary>UnknownJoint.</summary>
  kUnknownJoint = 68150, // 0x00010A36
}
