// Decompiled with JetBrains decompiler
// Type: Inventor.SurfaceTextureTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of surfacetexture.</summary>
[Guid("4D2EE0B2-3F4C-475D-9D53-C3B17938303E")]
public enum SurfaceTextureTypeEnum
{
  /// <summary>Basic surfacetexture type.</summary>
  kBasicSurfaceType = 76801, // 0x00012C01
  /// <summary>MaterialRemovalRequired surfacetexture type.</summary>
  kMaterialRemovalRequiredSurfaceType = 76802, // 0x00012C02
  /// <summary>MaterialRemovalProhibited surfacetexture type.</summary>
  kMaterialRemovalProhibitedSurfaceType = 76803, // 0x00012C03
}
