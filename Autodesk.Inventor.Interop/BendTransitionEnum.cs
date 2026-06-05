// Decompiled with JetBrains decompiler
// Type: Inventor.BendTransitionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying Bend Transition.</summary>
[Guid("FFD2AEBA-5B42-4053-BFD6-9CBDDC7418DC")]
public enum BendTransitionEnum
{
  /// <summary>Constants identifying No Bend Transition.</summary>
  kNoBendTransition = 28161, // 0x00006E01
  /// <summary>Constants identifying Intersection Bend Transition.</summary>
  kIntersectionBendTransition = 28162, // 0x00006E02
  /// <summary>Constants identifying Straight Line Bend Transition.</summary>
  kStraightLineBendTransition = 28163, // 0x00006E03
  /// <summary>Constants identifying Arc Bend Transition.</summary>
  kArcBendTransition = 28164, // 0x00006E04
  /// <summary>Constants identifying default bend transition.</summary>
  kDefaultBendTransition = 28165, // 0x00006E05
  /// <summary>Constants identifying trim to bend bend Transition.</summary>
  kTrimToBendBendTransition = 28166, // 0x00006E06
}
