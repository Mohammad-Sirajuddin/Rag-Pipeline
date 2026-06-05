// Decompiled with JetBrains decompiler
// Type: Inventor.ImportedSurfaceOrganizationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Specifies the surface organization type.</summary>
[Guid("99E380D6-9C0A-49DB-B272-E7768AA9CAC6")]
public enum ImportedSurfaceOrganizationTypeEnum
{
  /// <summary>Indicates the surfaces are imported as individual bodies.</summary>
  kImportedAsSurfaceBodies = 108801, // 0x0001A901
  /// <summary>Indicates surfaces are imported as composite features.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kImportedAsCompositeFeatures = 108802, // 0x0001A902
  /// <summary>Indicates surfaces are imported as a single composite feature.</summary>
  kImportedAsSingleCompositeFeature = 108803, // 0x0001A903
  /// <summary>Indicates surfaces are imported as auto-stitched composite features.</summary>
  kImportedAsStitchedComposites = 108804, // 0x0001A904
}
