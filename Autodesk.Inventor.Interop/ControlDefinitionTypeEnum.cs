// Decompiled with JetBrains decompiler
// Type: Inventor.ControlDefinitionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum specifying the type of controldefinition.</summary>
[Guid("786AA0EE-F601-4AA6-8186-673F27232697")]
public enum ControlDefinitionTypeEnum
{
  /// <summary>A Button ControlDefinition.</summary>
  kButtonDefinition = 42753, // 0x0000A701
  /// <summary>A Button ControlDefinition.</summary>
  kComboBoxDefinition = 42754, // 0x0000A702
  /// <summary>A Macro ControlDefinition.</summary>
  kMacroControlDefinition = 42755, // 0x0000A703
}
