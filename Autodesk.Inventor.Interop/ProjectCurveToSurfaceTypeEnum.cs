// Decompiled with JetBrains decompiler
// Type: Inventor.ProjectCurveToSurfaceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants specifying the ProjectCurveToSurface type.</summary>
[Guid("310266D5-F953-4ED1-86CE-DF22C6C85E49")]
public enum ProjectCurveToSurfaceTypeEnum
{
  /// <summary>Project along vector.</summary>
  kProjectAlongVectorType = 117505, // 0x0001CB01
  /// <summary>Project to closest point.</summary>
  kProjectToClosestPointType = 117506, // 0x0001CB02
  /// <summary>Wrap to surface.</summary>
  kWrapToSurfaceType = 117507, // 0x0001CB03
}
