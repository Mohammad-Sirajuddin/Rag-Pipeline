// Decompiled with JetBrains decompiler
// Type: Inventor.ImportedModelEntityStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Specifies the include state for a model entity.</summary>
[Guid("E03734ED-D491-45E2-A3A4-CDB238CA7230")]
public enum ImportedModelEntityStatusEnum
{
  /// <summary>Indicates a model entity is included in the result.</summary>
  kIncludedStatus = 109569, // 0x0001AC01
  /// <summary>Indicates a model entity is excluded from the result.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kAExcludedStatus = 109570, // 0x0001AC02
  /// <summary>Indicates a model entity is excluded from the result.</summary>
  kExcludedStatus = 109570, // 0x0001AC02
  /// <summary>Indicates that the surfaces within an entity will be created as individual surfaces.</summary>
  kImportedAsIndividualSurfacesStatus = 109571, // 0x0001AC03
}
