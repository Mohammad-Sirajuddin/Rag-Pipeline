// Decompiled with JetBrains decompiler
// Type: Inventor.BackgroundTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum for the different background types.</summary>
[Guid("E23B26FE-0E20-4709-8EDF-0A90518AE9B3")]
public enum BackgroundTypeEnum
{
  /// <summary>The background consists of one color.</summary>
  kOneColorBackgroundType = 52737, // 0x0000CE01
  /// <summary>The background consists of a color gradient.</summary>
  kGradientBackgroundType = 52738, // 0x0000CE02
  /// <summary>The background consists of an image.</summary>
  kImageBackgroundType = 52739, // 0x0000CE03
}
