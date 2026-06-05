// Decompiled with JetBrains decompiler
// Type: Inventor.ProjectionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants specifying the projection type.</summary>
[Guid("F1D0D3B6-3CE0-448B-91DD-300138D34C22")]
public enum ProjectionTypeEnum
{
  /// <summary>Orthographic projection.</summary>
  kOrthographicProjection = 86273, // 0x00015101
  /// <summary>Perspective projection.</summary>
  kPerspectiveProjection = 86274, // 0x00015102
  /// <summary>Perspective projection with ortho faces.</summary>
  kPerspectiveProjectionWithOrthoFaces = 86275, // 0x00015103
}
