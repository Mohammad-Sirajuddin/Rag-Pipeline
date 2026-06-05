// Decompiled with JetBrains decompiler
// Type: Inventor.ShortcutTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Shortcut Types.</summary>
[Guid("58FA10D9-8D87-480C-BE8C-1FA2FC14C043")]
public enum ShortcutTypeEnum
{
  /// <summary>No Shortcut.</summary>
  kNoShortcut = 68353, // 0x00010B01
  /// <summary>Commmand Alias.</summary>
  kAliasShortcut = 68354, // 0x00010B02
  /// <summary>Accelerator shortcut.</summary>
  kAcceleratorShortcut = 68355, // 0x00010B03
}
