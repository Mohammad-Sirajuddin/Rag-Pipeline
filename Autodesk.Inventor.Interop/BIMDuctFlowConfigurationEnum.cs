// Decompiled with JetBrains decompiler
// Type: Inventor.BIMDuctFlowConfigurationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Duct Flow Configuration Types.</summary>
[Guid("E0284776-F377-448F-B692-5C67FCBA13D6")]
public enum BIMDuctFlowConfigurationEnum
{
  /// <summary>Calculated Flow Configuration Type.</summary>
  kCalculatedDuctFlowConfigurationType = 93105, // 0x00016BB1
  /// <summary>Preset Flow Configuration Type.</summary>
  kPresetDuctFlowConfigurationType = 93106, // 0x00016BB2
  /// <summary>System Flow Configuration Type.</summary>
  kSystemDuctFlowConfigurationType = 93107, // 0x00016BB3
}
