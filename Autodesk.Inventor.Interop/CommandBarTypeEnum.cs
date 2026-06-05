// Decompiled with JetBrains decompiler
// Type: Inventor.CommandBarTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Command Bar Type.</summary>
[Guid("68DE9C27-4767-4C2C-BF1C-42CA9C62DF22")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum CommandBarTypeEnum
{
  /// <summary>Regular CommandBar.</summary>
  kRegularCommandBar = 43265, // 0x0000A901
  /// <summary>A Popup CommandBar.</summary>
  kPopUpCommandBar = 43266, // 0x0000A902
  /// <summary>A SplitButton CommandBar.</summary>
  kSplitButtonCommandBar = 43267, // 0x0000A903
  /// <summary>A SplitButtonMRU CommandBar.</summary>
  kSplitButtonMRUCommandBar = 43268, // 0x0000A904
  /// <summary>A SplitButtonMRU CommandBar.</summary>
  kButtonPopupCommandBar = 43269, // 0x0000A905
}
