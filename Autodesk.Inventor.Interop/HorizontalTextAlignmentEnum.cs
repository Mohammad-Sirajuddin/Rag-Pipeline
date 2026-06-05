// Decompiled with JetBrains decompiler
// Type: Inventor.HorizontalTextAlignmentEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the horizontal positioning of text about a given point coordinate.</summary>
[Guid("782BCF4E-8684-4517-9BF9-543F72EA46D3")]
public enum HorizontalTextAlignmentEnum
{
  /// <summary>Text centered about the supplied point.</summary>
  kAlignTextCenter = 19969, // 0x00004E01
  /// <summary>Text left-justified about the supplied point.</summary>
  kAlignTextLeft = 19970, // 0x00004E02
  /// <summary>Text right-justified about the supplied point.</summary>
  kAlignTextRight = 19971, // 0x00004E03
}
