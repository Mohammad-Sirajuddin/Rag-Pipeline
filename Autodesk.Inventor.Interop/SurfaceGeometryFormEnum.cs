// Decompiled with JetBrains decompiler
// Type: Inventor.SurfaceGeometryFormEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Surface geometry form enum.</summary>
[Guid("5DF86065-6B16-11D3-B794-0060B0F159EF")]
public enum SurfaceGeometryFormEnum
{
  /// <summary>Surface geometry form is closed UV loops.</summary>
  SurfaceGeometryForm_ClosedUVLoops = 1,
  /// <summary>Surface geometry form is not closed UV loops.</summary>
  SurfaceGeometryForm_Not_ClosedUVLoops = 2,
  /// <summary>Surface geometry form is NURBS (non-uniform rational B-spline).</summary>
  SurfaceGeometryForm_NURBS = 4,
  /// <summary>Surface geometry form is not NURBS (non-uniform rational B-spline).</summary>
  SurfaceGeometryForm_Not_NURBS = 8,
  /// <summary>Convert procedural surfaces to more accurate NURB approximations.  This may result in splitting faces and edges as necessary.</summary>
  SurfaceGeometryForm_ProceduralToNURBS = 16, // 0x00000010
}
