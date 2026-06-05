// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionTextModifierEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the various types of dimension text modifier.</summary>
[Guid("FD04B469-9991-497A-91CF-E508F230361E")]
public enum DimensionTextModifierEnum
{
  /// <summary>Above for horizontal.</summary>
  kAboveForHorizontal = 101377, // 0x00018C01
  /// <summary>Outside dimension line.</summary>
  kOutsideDimensionLine = 101378, // 0x00018C02
  /// <summary>No modifier.</summary>
  kNoModifier = 101379, // 0x00018C03
  /// <summary>Outside for angles 30 to 210.</summary>
  kOutsideForAngles30to210 = 101380, // 0x00018C04
}
