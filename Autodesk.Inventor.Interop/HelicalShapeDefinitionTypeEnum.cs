// Decompiled with JetBrains decompiler
// Type: Inventor.HelicalShapeDefinitionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying shape definition type of a helical curve.</summary>
[Guid("E99F635C-510F-4FFA-8637-F3AADC28E381")]
public enum HelicalShapeDefinitionTypeEnum
{
  /// <summary>Pitch and revolution shape type.</summary>
  kPitchAndRevolutionShapeType = 115713, // 0x0001C401
  /// <summary>Pitch and height shape type.</summary>
  kPitchAndHeightShapeType = 115714, // 0x0001C402
  /// <summary>Revolution and height shape type.</summary>
  kRevolutionAndHeightShapeType = 115715, // 0x0001C403
  /// <summary>Spiral shape type.</summary>
  kSpiralShapeType = 115716, // 0x0001C404
}
