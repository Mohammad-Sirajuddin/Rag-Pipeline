// Decompiled with JetBrains decompiler
// Type: Inventor.MaterialDisplayUnitsEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>units used when material information is displayed in the user interface.</summary>
[Guid("907B0C5F-F620-4778-BBDE-E2F3CD9BC9CA")]
public enum MaterialDisplayUnitsEnum
{
  /// <summary>Values are displayed using MPa, kg, J.</summary>
  kMaterialDisplayUnitsMetricStandard = 98817, // 0x00018201
  /// <summary>Values are displayed using m, kg, Pa.</summary>
  kMaterialDisplayUnitsMetricMKS = 98818, // 0x00018202
  /// <summary>Values are displayed using mm, N, MPa.</summary>
  kMaterialDisplayUnitsMetricMMNS = 98819, // 0x00018203
  /// <summary>Values are displayed using cm, g, dyne.</summary>
  kMaterialDisplayUnitsMetricCGS = 98820, // 0x00018204
  /// <summary>Values are displayed using µm, N, N/µm^2.</summary>
  kMaterialDisplayUnitsMetricUMNS = 98821, // 0x00018205
  /// <summary>Values are displayed using ksi, psi, BTU.</summary>
  kMaterialDisplayUnitsEnglishStandard = 98822, // 0x00018206
  /// <summary>Values are displayed using in, lbmass, psi.</summary>
  kMaterialDisplayUnitsEnglishInch = 98823, // 0x00018207
  /// <summary>Values are displayed using ft, lbmass, psf.</summary>
  kMaterialDisplayUnitsEnglishFoot = 98824, // 0x00018208
}
