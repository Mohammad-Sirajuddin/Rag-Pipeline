// Decompiled with JetBrains decompiler
// Type: Inventor.StartupHelpFocusTopicEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the focus topic of the help dialog box that is displayed on startup of Autodesk Inventor.</summary>
[Guid("D36B2540-8018-46EB-80B5-A920A316F141")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum StartupHelpFocusTopicEnum
{
  /// <summary>Inventor Classic Startup Help Topic.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kInventorClassicStartupHelpTopic = 71169, // 0x00011601
  /// <summary>Inventor For Autocad Startup Help Topic.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kInventorForAutocadStartupHelpTopic = 71170, // 0x00011602
}
