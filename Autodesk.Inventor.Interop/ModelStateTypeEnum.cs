// Decompiled with JetBrains decompiler
// Type: Inventor.ModelStateTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Model state types.</summary>
[Guid("AFE1283A-233A-4ACF-B412-DB84C5994CC0")]
public enum ModelStateTypeEnum
{
  /// <summary>Master model state.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kMasterModelStateType = 118017, // 0x0001CD01
  /// <summary>Primary model state.</summary>
  kPrimaryModelStateType = 118017, // 0x0001CD01
  /// <summary>Substitute model state.</summary>
  kSubstituteModelStateType = 118018, // 0x0001CD02
  /// <summary>Custom model state.</summary>
  kCustomModelStateType = 118019, // 0x0001CD03
  /// <summary>Last active model state.</summary>
  kLastActiveModelStateType = 118020, // 0x0001CD04
}
