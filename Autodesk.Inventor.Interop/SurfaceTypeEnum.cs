// Decompiled with JetBrains decompiler
// Type: Inventor.SurfaceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Surface type enum.</summary>
[Guid("5DF86088-6B16-11D3-B794-0060B0F159EF")]
public enum SurfaceTypeEnum
{
  /// <summary>Unknown surface.</summary>
  kUnknownSurface = 5889, // 0x00001701
  /// <summary>Plane surface.</summary>
  kPlaneSurface = 5890, // 0x00001702
  /// <summary>Cylinder surface.</summary>
  kCylinderSurface = 5891, // 0x00001703
  /// <summary>Elliptical cylinder surface.</summary>
  kEllipticalCylinderSurface = 5892, // 0x00001704
  /// <summary>Cone surface.</summary>
  kConeSurface = 5893, // 0x00001705
  /// <summary>Elliptical cone surface.</summary>
  kEllipticalConeSurface = 5894, // 0x00001706
  /// <summary>Torus surface.</summary>
  kTorusSurface = 5895, // 0x00001707
  /// <summary>Sphere surface.</summary>
  kSphereSurface = 5896, // 0x00001708
  /// <summary>Bspline surface.</summary>
  kBSplineSurface = 5897, // 0x00001709
}
