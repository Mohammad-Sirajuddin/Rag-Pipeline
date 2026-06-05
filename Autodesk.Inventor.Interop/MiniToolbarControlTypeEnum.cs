// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarControlTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that specifies the MiniToolbar Control type.</summary>
[Guid("7A31CF96-7B88-4254-890D-407FD545628E")]
public enum MiniToolbarControlTypeEnum
{
  /// <summary>Button control type.</summary>
  kButton = 95233, // 0x00017401
  /// <summary>CheckBox control type.</summary>
  kCheckBox = 95234, // 0x00017402
  /// <summary>ComboBox control type.</summary>
  kComboBox = 95235, // 0x00017403
  /// <summary>Dropdown control type.</summary>
  kDropdown = 95236, // 0x00017404
  /// <summary>Label control type.</summary>
  kLabel = 95237, // 0x00017405
  /// <summary>Separator control type.</summary>
  kSeparator = 95239, // 0x00017407
  /// <summary>ValueEditor control type.</summary>
  kValueEditor = 95240, // 0x00017408
  /// <summary>Slider control type.</summary>
  kSlider = 95241, // 0x00017409
  /// <summary>TextEditor control type.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kTextEditor = 95242, // 0x0001740A
  /// <summary>TextBox control type.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kTextBox = 95243, // 0x0001740B
}
