// Decompiled with JetBrains decompiler
// Type: Inventor.MeshFeaturesVisibilityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the visibility types of the Mesh Features .</summary>
[Guid("49669065-9117-4CFF-87B0-9CEC4F8B5289")]
public enum MeshFeaturesVisibilityEnum
{
  /// <summary>All mesh features are visiable.</summary>
  kAllMeshFeaturesVisible = 111105, // 0x0001B201
  /// <summary>No mesh features are visiable.</summary>
  kNoMeshFeaturesVisible = 111106, // 0x0001B202
  /// <summary>Some mesh features are visiable.</summary>
  kSomeMeshFeaturesVisible = 111107, // 0x0001B203
}
