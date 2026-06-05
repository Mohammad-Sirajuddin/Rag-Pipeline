// Decompiled with JetBrains decompiler
// Type: Inventor.AppearanceSourceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>types of appearance source.</summary>
[Guid("16530F72-C1DA-469F-8100-8A18BADA20ED")]
public enum AppearanceSourceTypeEnum
{
  /// <summary>Override.</summary>
  kOverrideAppearance = 100609, // 0x00018901
  /// <summary>Feature.</summary>
  kFeatureAppearance = 100610, // 0x00018902
  /// <summary>Body.</summary>
  kBodyAppearance = 100611, // 0x00018903
  /// <summary>Part.</summary>
  kPartAppearance = 100612, // 0x00018904
  /// <summary>Welds.</summary>
  kWeldsAppearance = 100613, // 0x00018905
  /// <summary>Material.</summary>
  kMaterialAppearance = 100614, // 0x00018906
  /// <summary>Component Occurrence.</summary>
  kComponentOccurrenceAppearance = 100615, // 0x00018907
  /// <summary>Default.</summary>
  kDefaultAppearance = 100616, // 0x00018908
  /// <summary>Mesh.</summary>
  kMeshFeatureAppearance = 100617, // 0x00018909
}
