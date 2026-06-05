// Decompiled with JetBrains decompiler
// Type: Inventor.VerticalTextAlignmentEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the vertical positioning of text about a given point coordinate.</summary>
[Guid("F18E8450-4F98-11D5-8E32-0010B547BBF8")]
public enum VerticalTextAlignmentEnum
{
  /// <summary>Text centered about the supplied point.</summary>
  kAlignTextMiddle = 25601, // 0x00006401
  /// <summary>Text positioned above the supplied point.</summary>
  kAlignTextUpper = 25602, // 0x00006402
  /// <summary>Text positioned below the supplied point.</summary>
  kAlignTextLower = 25603, // 0x00006403
  /// <summary>Text positioned at the supplied point. Applies to sketch text only.</summary>
  kAlignTextBaseline = 25604, // 0x00006404
}
