// Decompiled with JetBrains decompiler
// Type: Inventor.CustomSettingsTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>CustomSettings Types.</summary>
[Guid("D21E38F6-F9BA-4723-801D-621B82075BC8")]
public enum CustomSettingsTypeEnum
{
  /// <summary>Application Options.</summary>
  kApplicationOptions = 116225, // 0x0001C601
  /// <summary>User Customization Settings.</summary>
  kUserCustomizationSettings = 116226, // 0x0001C602
  /// <summary>iLogic Settings.</summary>
  kiLogicSettings = 116227, // 0x0001C603
  /// <summary>Command Presets.</summary>
  kCommandPresets = 116228, // 0x0001C604
  /// <summary>Command Settings.</summary>
  kCommandSettings = 116229, // 0x0001C605
}
