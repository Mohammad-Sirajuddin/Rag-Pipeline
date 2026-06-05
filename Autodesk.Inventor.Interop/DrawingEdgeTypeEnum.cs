// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingEdgeTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the edge type of a drawing curve.</summary>
[Guid("418EC924-7798-484C-A479-7FB136DF88F1")]
public enum DrawingEdgeTypeEnum
{
  /// <summary>Thread edge.</summary>
  kThreadEdge = 82689, // 0x00014301
  /// <summary>Bend up edge.</summary>
  kBendUpEdge = 82690, // 0x00014302
  /// <summary>Bend down edge.</summary>
  kBendDownEdge = 82691, // 0x00014303
  /// <summary>Bend extent edge.</summary>
  kBendExtentEdge = 82692, // 0x00014304
  /// <summary>Punch down edge.</summary>
  kPunchDownEdge = 82693, // 0x00014305
  /// <summary>Tangent edge.</summary>
  kTangentEdge = 82694, // 0x00014306
  /// <summary>Unknown.</summary>
  kUnknownEdge = 82695, // 0x00014307
  /// <summary>Punch up edge.</summary>
  kPunchUpEdge = 82696, // 0x00014308
  /// <summary>Contour roll edge.</summary>
  kContourRollEdge = 82697, // 0x00014309
}
