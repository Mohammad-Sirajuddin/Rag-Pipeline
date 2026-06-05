// Decompiled with JetBrains decompiler
// Type: Inventor.HolePlacementTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Hole Placement Type enum.</summary>
[Guid("1A70E8BD-6BA3-4BCC-970D-48DA90630DD4")]
public enum HolePlacementTypeEnum
{
  /// <summary>Sketch Placement.</summary>
  kSketchPlacementType = 48897, // 0x0000BF01
  /// <summary>Linear Placement.</summary>
  kLinearPlacementType = 48898, // 0x0000BF02
  /// <summary>Concentric Placement.</summary>
  kConcentricPlacementType = 48899, // 0x0000BF03
  /// <summary>Point Placement.</summary>
  kPointPlacementType = 48900, // 0x0000BF04
}
