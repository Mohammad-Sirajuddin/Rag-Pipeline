// Decompiled with JetBrains decompiler
// Type: Inventor.ControlTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ControlType.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden)]
[Guid("884D4EBF-798D-4ADB-875E-84A167D04451")]
public enum ControlTypeEnum
{
  /// <summary>PopUp Control.</summary>
  kPopupControl = 45057, // 0x0000B001
  /// <summary>MRUPopUp Control.</summary>
  kButtonPopupControl = 45058, // 0x0000B002
  /// <summary>SplitButton MRU Control.</summary>
  kSplitButtonMRUControl = 45059, // 0x0000B003
  /// <summary>SplitButton Control.</summary>
  kSplitButtonControl = 45060, // 0x0000B004
  /// <summary>Button Control.</summary>
  kButtonControl = 45061, // 0x0000B005
  /// <summary>ComboBox Control.</summary>
  kComboBoxControl = 45062, // 0x0000B006
  /// <summary>Macro Control.</summary>
  kMacroControl = 45063, // 0x0000B007
  /// <summary>Unknown or Orphaned control.</summary>
  kUnknownControl = 45064, // 0x0000B008
  /// <summary>Separator control.</summary>
  kSeparatorControl = 45065, // 0x0000B009
  /// <summary>Gallery control.</summary>
  kGalleryControl = 45066, // 0x0000B00A
  /// <summary>Toggle Popup control.</summary>
  kTogglePopupControl = 45067, // 0x0000B00B
}
