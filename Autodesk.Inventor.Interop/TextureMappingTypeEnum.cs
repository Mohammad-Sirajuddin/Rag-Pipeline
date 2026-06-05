// Decompiled with JetBrains decompiler
// Type: Inventor.TextureMappingTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>types of texture mapping.</summary>
[Guid("4880711D-BD71-4715-8C06-0783676CBC49")]
public enum TextureMappingTypeEnum
{
  /// <summary>No mapping.</summary>
  kNoMappingType = 100865, // 0x00018A01
  /// <summary>Automatic.</summary>
  kAutomaticMappingType = 100866, // 0x00018A02
  /// <summary>Box.</summary>
  kBoxMappingType = 100867, // 0x00018A03
  /// <summary>Cylindrical.</summary>
  kCylindricalMappingType = 100868, // 0x00018A04
  /// <summary>Planar.</summary>
  kPlanarMappingType = 100869, // 0x00018A05
  /// <summary>Spherical.</summary>
  kSphericalMappingType = 100870, // 0x00018A06
}
