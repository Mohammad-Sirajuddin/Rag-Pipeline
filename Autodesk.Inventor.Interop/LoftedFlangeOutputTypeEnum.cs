// Decompiled with JetBrains decompiler
// Type: Inventor.LoftedFlangeOutputTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the constants used to specify the technique used when calculating a lofted flange.</summary>
[Guid("6901379F-3E5A-45CA-9000-52229ABB5837")]
public enum LoftedFlangeOutputTypeEnum
{
  /// <summary>Die Formed LoftedFlange.</summary>
  kDieFormedLoftedFlange = 91137, // 0x00016401
  /// <summary>Press Brake LoftedFlange using Chord Tolerance.</summary>
  kPressBrakeChordToleranceLoftedFlange = 91138, // 0x00016402
  /// <summary>Press Brake LoftedFlange using Facet Angle.</summary>
  kPressBrakeFacetAngleLoftedFlange = 91139, // 0x00016403
  /// <summary>Press Brake LoftedFlange using Facet Distance.</summary>
  kPressBrakeFacetDistanceLoftedFlange = 91140, // 0x00016404
}
