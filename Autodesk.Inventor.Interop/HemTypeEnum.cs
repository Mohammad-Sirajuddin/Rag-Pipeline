// Decompiled with JetBrains decompiler
// Type: Inventor.HemTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the constants used to specify the type of hems for a hem feature.</summary>
[Guid("3C0CCC65-1AE1-42D9-950A-07E66186DF19")]
public enum HemTypeEnum
{
  /// <summary>Single hem type.</summary>
  kSingleHemType = 75265, // 0x00012601
  /// <summary>Teardrop hem type.</summary>
  kTeardropHemType = 75266, // 0x00012602
  /// <summary>Rolled hem type.</summary>
  kRolledHemType = 75267, // 0x00012603
  /// <summary>Double hem type.</summary>
  kDoubleHemType = 75268, // 0x00012604
}
