// Decompiled with JetBrains decompiler
// Type: Inventor.iFeatureEntityInputTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Bits indicating valid entity types for iFeature input.</summary>
[Guid("87175310-3EC5-4860-9DCB-6B12CD8A8846")]
public enum iFeatureEntityInputTypeEnum
{
  /// <summary>Type not defined in the list.</summary>
  kiFeatureEntityInputTypeUnknown = 0,
  /// <summary>Vertex type.</summary>
  kiFeatureEntityInputTypeVertex = 1,
  /// <summary>Sketch Point type.</summary>
  kiFeatureEntityInputTypeSketchPoint = 2,
  /// <summary>Work Point type.</summary>
  kiFeatureEntityInputTypeWorkPoint = 4,
  /// <summary>Any edge type.</summary>
  kiFeatureEntityInputTypeGenericEdge = 8,
  /// <summary>Linear edge type.</summary>
  kiFeatureEntityInputTypeLinearEdge = 16, // 0x00000010
  /// <summary>Circular or elliptical edge type.</summary>
  kiFeatureEntityInputTypeCircularEdge = 32, // 0x00000020
  /// <summary>Work axis type.</summary>
  kiFeatureEntityInputTypeWorkAxis = 64, // 0x00000040
  /// <summary>Sketch curve type.</summary>
  kiFeatureEntityInputTypeGenericSketchCurve = 128, // 0x00000080
  /// <summary>Linear sketch curve type.</summary>
  kiFeatureEntityInputTypeLinearSketchCurve = 256, // 0x00000100
  /// <summary>Circular sketch curve type.</summary>
  kiFeatureEntityInputTypeCircularSketchCurve = 512, // 0x00000200
  /// <summary>Elliptical sketch curve type.</summary>
  kiFeatureEntityInputTypeEllipticalSketchCurve = 1024, // 0x00000400
  /// <summary>Spline sketch curve type.</summary>
  kiFeatureEntityInputTypeSplineSketchCurve = 2048, // 0x00000800
  /// <summary>Planar face type.</summary>
  kiFeatureEntityInputTypePlanarFace = 4096, // 0x00001000
  /// <summary>Work plane type.</summary>
  kiFeatureEntityInputTypeWorkPlane = 8192, // 0x00002000
  /// <summary>Generic surface type.</summary>
  kiFeatureEntityInputTypeGenericSurface = 16384, // 0x00004000
  /// <summary>Cylindrical surface type.</summary>
  kiFeatureEntityInputTypeCylindricalSurface = 32768, // 0x00008000
  /// <summary>Conical surface type.</summary>
  kiFeatureEntityInputTypeConicalSurface = 65536, // 0x00010000
  /// <summary>Spherical surface type.</summary>
  kiFeatureEntityInputTypeSphericalSurface = 131072, // 0x00020000
  /// <summary>Toroidal surface type.</summary>
  kiFeatureEntityInputTypeToroidalSurface = 262144, // 0x00040000
}
