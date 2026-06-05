// Decompiled with JetBrains decompiler
// Type: Inventor.ButtonDisplayEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Button Display Style.</summary>
[Guid("CC58B815-103F-42FD-89A4-91DACFAD198D")]
public enum ButtonDisplayEnum
{
  /// <summary>Do not show Text with Icons on a Button.</summary>
  kNoTextWithIcon = 43009, // 0x0000A801
  /// <summary>Always display Text on a Button.</summary>
  kAlwaysDisplayText = 43010, // 0x0000A802
  /// <summary>Display Text in Learning mode on a Button.</summary>
  kDisplayTextInLearningMode = 43011, // 0x0000A803
}
