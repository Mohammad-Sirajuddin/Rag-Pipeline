// Decompiled with JetBrains decompiler
// Type: Inventor.EdgeSymbolIndicationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the edge symbol indication types.</summary>
[Guid("FE1FE304-7F2E-4431-8444-3F1D50C049D7")]
public enum EdgeSymbolIndicationTypeEnum
{
  /// <summary>All edges of a part indication.</summary>
  kAllEdgesIndicationType = 125441, // 0x0001EA01
  /// <summary>Indication of outer edge.</summary>
  kOuterEdgeIndicationType = 125442, // 0x0001EA02
  /// <summary>Indication of inner edge.</summary>
  kInnerEdgeIndicationType = 125443, // 0x0001EA03
  /// <summary>Place as a Majority Symbol. Condition for one exception.</summary>
  kMajoritySymbolWithOneExceptionIndicationType = 125444, // 0x0001EA04
  /// <summary>Place as a Majority Symbol. Condition for all edges with more than one exception.</summary>
  kMajoritySymbolWithMoreExceptionIndicationType = 125445, // 0x0001EA05
}
