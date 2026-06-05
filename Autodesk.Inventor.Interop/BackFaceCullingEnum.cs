// Decompiled with JetBrains decompiler
// Type: Inventor.BackFaceCullingEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying kind of application of the normals in the associated normal-set.</summary>
[Guid("B2929092-38CD-457E-AC23-BB890E2A721A")]
public enum BackFaceCullingEnum
{
  /// <summary>render triangles of the primitive from both sides.</summary>
  kCullNone = 96769, // 0x00017A01
  /// <summary>render triangles of the primitive only if its vertexes are clockwise on the screen.</summary>
  kCullCW = 96770, // 0x00017A02
  /// <summary>render triangles of the primitive only if its vertexes are counterclockwise on the screen.</summary>
  kCullCCW = 96771, // 0x00017A03
}
