// Decompiled with JetBrains decompiler
// Type: Inventor.CornerReliefPlacementEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the corner relief placement.</summary>
[Guid("312B9A35-2354-40DC-9E4C-9E50BC6C2899")]
public enum CornerReliefPlacementEnum
{
  /// <summary>Constants identifying round corner relief placed at intersection of bend centerlines.</summary>
  kRoundCornerReliefAtIntersection = 110593, // 0x0001B001
  /// <summary>Constants identifying round corner relief placed tangential to flange edges.</summary>
  kRoundCornerReliefTangent = 110594, // 0x0001B002
  /// <summary>Constants identifying round corner relief placed at base vertex.</summary>
  kRoundCornerReliefAtVertex = 110595, // 0x0001B003
  /// <summary>Constants identifying square corner relief placed at intersection of bend centerlines.</summary>
  kSquareCornerReliefAtIntersection = 110596, // 0x0001B004
  /// <summary>Constants identifying square corner relief placed at base vertex.</summary>
  kSquareCornerReliefAtVertex = 110597, // 0x0001B005
}
