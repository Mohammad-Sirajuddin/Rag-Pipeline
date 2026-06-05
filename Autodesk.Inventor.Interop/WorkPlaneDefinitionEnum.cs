// Decompiled with JetBrains decompiler
// Type: Inventor.WorkPlaneDefinitionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identitfying work plane definition types.</summary>
[Guid("2C167871-83FF-11D4-8DDB-0010B541CAA8")]
public enum WorkPlaneDefinitionEnum
{
  /// <summary>Three point work plane definition.</summary>
  kThreePointsWorkPlane = 12033, // 0x00002F01
  /// <summary>Two line work plane definition.</summary>
  kTwoLinesWorkPlane = 12034, // 0x00002F02
  /// <summary>Line and point work plane definition.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kLineAndPointWorkPlane = 12035, // 0x00002F03
  /// <summary>Plane and point work plane definition.</summary>
  kPlaneAndPointWorkPlane = 12036, // 0x00002F04
  /// <summary>Line, plane, and angle work plane definition.</summary>
  kLinePlaneAndAngleWorkPlane = 12037, // 0x00002F05
  /// <summary>Plane and offset work plane definition.</summary>
  kPlaneAndOffsetWorkPlane = 12038, // 0x00002F06
  /// <summary>Line and tangent face work plane definition.</summary>
  kLineAndTangentWorkPlane = 12039, // 0x00002F07
  /// <summary>Plane and tangent face work plane definition.</summary>
  kPlaneAndTangentWorkPlane = 12040, // 0x00002F08
  /// <summary>Fixed work plane definition.</summary>
  kFixedWorkPlane = 12041, // 0x00002F09
  /// <summary>Normal to curve work plane definition.</summary>
  kNormalToCurveWorkPlane = 12042, // 0x00002F0A
  /// <summary>Two planes work plane definition.</summary>
  kTwoPlanesWorkPlane = 12043, // 0x00002F0B
  /// <summary>Assembly work plane definition.</summary>
  kAssemblyWorkPlane = 12044, // 0x00002F0C
  /// <summary>Point and tangent work plane definition.</summary>
  kPointAndTangentWorkPlane = 12045, // 0x00002F0D
  /// <summary>Torus mid-plane work plane definition.</summary>
  kTorusMidPlaneWorkPlane = 12046, // 0x00002F0E
}
