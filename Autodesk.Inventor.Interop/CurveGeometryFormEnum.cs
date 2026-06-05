// Decompiled with JetBrains decompiler
// Type: Inventor.CurveGeometryFormEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Curve geometry form enum.</summary>
[Guid("5DF86029-6B16-11D3-B794-0060B0F159EF")]
public enum CurveGeometryFormEnum
{
  /// <summary>NURBS curve geometry form.</summary>
  CurveGeometryForm_NURBS = 1,
  /// <summary>Not NURBS curve geometry form.</summary>
  CurveGeometryForm_Not_NURBS = 2,
}
