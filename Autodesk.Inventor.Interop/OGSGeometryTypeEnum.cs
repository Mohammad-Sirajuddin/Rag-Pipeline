// Decompiled with JetBrains decompiler
// Type: Inventor.OGSGeometryTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>types of OGS geometry.</summary>
[Guid("354895AC-2B6A-432F-B6A3-7B01C41D2067")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum OGSGeometryTypeEnum
{
  /// <summary>Unknown.</summary>
  kUnknownOGSGeometryType = 100097, // 0x00018701
  /// <summary>Linear Edge.</summary>
  kLinearEdgeOGSGeometryType = 100098, // 0x00018702
  /// <summary>Circular Edge.</summary>
  kCircularEdgeOGSGeometryType = 100099, // 0x00018703
  /// <summary>Elliptical Edge.</summary>
  kEllipticalEdgeOGSGeometryType = 100100, // 0x00018704
  /// <summary>Spline Edge.</summary>
  kSplineEdgeOGSGeometryType = 100101, // 0x00018705
  /// <summary>Planar Face.</summary>
  kPlanarFaceOGSGeometryType = 100102, // 0x00018706
  /// <summary>Circular Cylindrical Face.</summary>
  kCircularCylindricalFaceOGSGeometryType = 100103, // 0x00018707
  /// <summary>Elliptic Cylindrical Face.</summary>
  kEllipticCylindricalFaceOGSGeometryType = 100104, // 0x00018708
  /// <summary>Circular Conical Face.</summary>
  kCircularConicalFaceOGSGeometryType = 100105, // 0x00018709
  /// <summary>Elliptical Conical Face.</summary>
  kEllipticalConicalFaceOGSGeometryType = 100106, // 0x0001870A
  /// <summary>Spherical Face.</summary>
  kSphericalFaceOGSGeometryType = 100107, // 0x0001870B
  /// <summary>Spline Face.</summary>
  kSplineFaceOGSGeometryType = 100108, // 0x0001870C
  /// <summary>Toroidal Face.</summary>
  kToroidalFaceOGSGeometryType = 100109, // 0x0001870D
}
