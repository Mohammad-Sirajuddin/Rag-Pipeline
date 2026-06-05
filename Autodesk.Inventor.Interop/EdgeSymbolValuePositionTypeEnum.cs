// Decompiled with JetBrains decompiler
// Type: Inventor.EdgeSymbolValuePositionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the edge symbol text position types.</summary>
[Guid("A9166B44-4850-4FE5-8884-FD36FC93DAEF")]
public enum EdgeSymbolValuePositionTypeEnum
{
  /// <summary>Edge symbol empty position type.</summary>
  kEdgeSymbolValueNoValues = 125185, // 0x0001E901
  /// <summary>Edge symbol text horizontal position type.</summary>
  kEdgeSymbolValueDirectionHorizontal = 125186, // 0x0001E902
  /// <summary>Edge symbol text vertical position type.</summary>
  kEdgeSymbolValueDirectionVertical = 125187, // 0x0001E903
  /// <summary>Edge symbol text vertical and horizontal position type.</summary>
  kEdgeSymbolValueDirectionVerticalAndHorizontal = 125188, // 0x0001E904
  /// <summary>Edge symbol text undefined position type.</summary>
  kEdgeSymbolValueDirectionUndefined = 125189, // 0x0001E905
}
