// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsSettingTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants specifying the graphics card optimization setting.</summary>
[Guid("3387CA7A-8378-4436-8187-3A2B026D62E5")]
public enum GraphicsSettingTypeEnum
{
  /// <summary>Use this setting for the highest quality realistic visualization.</summary>
  kQualityGraphicsSetting = 91649, // 0x00016601
  /// <summary>Use this setting when performance is desired over realistic visualization.</summary>
  kPerformanceGraphicsSetting = 91650, // 0x00016602
  /// <summary>Use this setting for graphics compatible with previous Inventor releases.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kCompatibilityGraphicsSetting = 91651, // 0x00016603
  /// <summary>Use this setting for conservative graphics hardware use with Inventor.</summary>
  kConservativeGraphicsSetting = 91652, // 0x00016604
}
