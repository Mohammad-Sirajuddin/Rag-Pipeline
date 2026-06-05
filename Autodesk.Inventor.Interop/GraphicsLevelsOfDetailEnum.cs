// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsLevelsOfDetailEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Bits indicating the Levels of Detail in the graphics system. It controls the fineness of the facets generated on the surfaces.</summary>
[Guid("39849E70-E5AA-11D3-B7A1-0060B0F159EF")]
public enum GraphicsLevelsOfDetailEnum
{
  /// <summary>Estimated fineness required for representing the model as just a blob.</summary>
  kMereDotRes = 8,
  /// <summary>Estimated fineness required for a very coarse picture.</summary>
  kVeryCoarseRes = 32, // 0x00000020
  /// <summary>Estimated fineness required for a coarse picture.</summary>
  kCoarseRes = 128, // 0x00000080
  /// <summary>Estimated fineness required for an averagely good picture.</summary>
  kMediumRes = 512, // 0x00000200
  /// <summary>Estimated fineness required for a good picture when you fit an 'average' model to full screen.</summary>
  kFullScreenHighRes = 2048, // 0x00000800
  /// <summary>Estimated fineness required for a good picture when you are zoomed in on an 'average' model.</summary>
  kZoomedInHighRes = 8192, // 0x00002000
}
