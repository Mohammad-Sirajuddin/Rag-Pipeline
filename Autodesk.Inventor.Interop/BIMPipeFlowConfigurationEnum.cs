// Decompiled with JetBrains decompiler
// Type: Inventor.BIMPipeFlowConfigurationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Pipe Flow Configuration Types.</summary>
[Guid("6D004D77-8737-4245-9F54-15395A6462D4")]
public enum BIMPipeFlowConfigurationEnum
{
  /// <summary>Calculated Flow Configuration Type.</summary>
  kCalculatedFlowConfigurationType = 92993, // 0x00016B41
  /// <summary>Preset Flow Configuration Type.</summary>
  kPresetFlowConfigurationType = 92994, // 0x00016B42
  /// <summary>System Flow Configuration Type.</summary>
  kSystemFlowConfigurationType = 92995, // 0x00016B43
  /// <summary>Fixture Units Flow Configuration Type.</summary>
  kFixtureUnitsFlowConfigurationType = 92996, // 0x00016B44
}
