// Decompiled with JetBrains decompiler
// Type: Inventor.MeshEdgesVisibilityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the visibility types of the mesh edges.</summary>
[Guid("9BB9A59E-9122-4F76-BD49-D90ED3959623")]
public enum MeshEdgesVisibilityEnum
{
  /// <summary>All mesh edges are visiable.</summary>
  kAllMeshEdgesVisible = 111361, // 0x0001B301
  /// <summary>No mesh edges are visiable.</summary>
  kNoMeshEdgesVisible = 111362, // 0x0001B302
  /// <summary>Some mesh edges are visiable.</summary>
  kSomeMeshEdgesVisible = 111363, // 0x0001B303
}
