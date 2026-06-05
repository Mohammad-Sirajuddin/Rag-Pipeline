// Decompiled with JetBrains decompiler
// Type: Inventor.WeldSymbolVariationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Drawing weld symbol weld symbol variation type enum.</summary>
[Guid("7EBA9EA9-2205-446F-A524-76573C7A75FD")]
public enum WeldSymbolVariationTypeEnum
{
  /// <summary>Fillet weld (ANSI).</summary>
  kFilletWeldANSI = 124417, // 0x0001E601
  /// <summary>Fillet weld (ISO/BSI/DIN/GB).</summary>
  kFilletWeldISOBSIDINGB = 124418, // 0x0001E602
  /// <summary>Fillet weld (JIS).</summary>
  kFilletWeldJIS = 124419, // 0x0001E603
  /// <summary>Plug weld (ANSI).</summary>
  kPlugWeldANSI = 124420, // 0x0001E604
  /// <summary>Plug weld, plug or slot weld USA (ISO/BSI/DIN/GB).</summary>
  kPlugWeldPlugOrSlotWeldUSAISOBSIDINGB = 124421, // 0x0001E605
  /// <summary>Plug weld (JIS).</summary>
  kPlugWeldJIS = 124422, // 0x0001E606
  /// <summary>Spot or projection weld (ANSI).</summary>
  kSpotOrProjectionWeldANSI = 124423, // 0x0001E607
  /// <summary>Spot or projection weld (ISO/BSI/DIN/GB).</summary>
  kSpotOrProjectionWeldISOBSIDINGB = 124424, // 0x0001E608
  /// <summary>Spot weld on reference line (ANSI).</summary>
  kSpotWeldOnReferenceLineANSI = 124425, // 0x0001E609
  /// <summary>Spot weld on reference line (ISO/BSI/DIN/GB).</summary>
  kSpotWeldOnReferenceLineISOBSIDINGB = 124426, // 0x0001E60A
  /// <summary>Seam weld (ANSI).</summary>
  kSeamWeldANSI = 124427, // 0x0001E60B
  /// <summary>Seam weld (ISO/BIS/DIN/GB).</summary>
  kSeamWeldISOBSIDINGB = 124428, // 0x0001E60C
  /// <summary>Seam weld on reference line (ANSI).</summary>
  kSeamWeldOnReferenceLineANSI = 124429, // 0x0001E60D
  /// <summary>Seam weld on reference line (ISO/BSI/DIN/GB).</summary>
  kSeamWeldOnReferenceLineISOBSIDINGB = 124430, // 0x0001E60E
  /// <summary>Back or backing weld (ANSI).</summary>
  kBackOrBackingWeldANSI = 124431, // 0x0001E60F
  /// <summary>Backing run, back or backing weld USA (ISO/BIS/DIN/GB).</summary>
  kBackingRunBackOrBackingWeldISOBSIDINGB = 124432, // 0x0001E610
  /// <summary>Bead weld (JIS).</summary>
  kBeadWeldJIS = 124433, // 0x0001E611
  /// <summary>Surfacing (ANSI).</summary>
  kSurfacingANSI = 124434, // 0x0001E612
  /// <summary>Surfacing (ISO/BIS/DIN/GB).</summary>
  kSurfacingISOBSIDINGB = 124435, // 0x0001E613
  /// <summary>Cladding (JIS).</summary>
  kCladdingJIS = 124436, // 0x0001E614
  /// <summary>Flange edge weld (ANSI).</summary>
  kFlangeEdgeWeldANSI = 124437, // 0x0001E615
  /// <summary>Butt weld (ISO/SBI/DIN/GB).</summary>
  kButtWeldISOBSIDINGB = 124438, // 0x0001E616
  /// <summary>Double flange (JIS).</summary>
  kDoubleFlangeJIS = 124439, // 0x0001E617
  /// <summary>Flange corner weld (ANSI).</summary>
  kFlangeCornerWeldANSI = 124440, // 0x0001E618
  /// <summary>Single flange (JIS).</summary>
  kSingleFlangeJIS = 124441, // 0x0001E619
  /// <summary>Square groove weld (ANSI).</summary>
  kSquareGrooveWeldANSI = 124442, // 0x0001E61A
  /// <summary>Square butt weld (ISO/BSI/DIN/GB).</summary>
  kSquareButtWeldISOBSIDINGB = 124443, // 0x0001E61B
  /// <summary>Square groove weld (JIS).</summary>
  kSquareGrooveWeldJIS = 124444, // 0x0001E61C
  /// <summary>V groove weld (ANSI).</summary>
  kVGrooveWeldANSI = 124445, // 0x0001E61D
  /// <summary>V butt weld (ISO/BSI/DIN/GB).</summary>
  kVButtWeldISOBSIDINGB = 124446, // 0x0001E61E
  /// <summary>V groove weld (JIS).</summary>
  kVGrooveWeldJIS = 124447, // 0x0001E61F
  /// <summary>Bevel groove weld (ANSI).</summary>
  kBevelGrooveWeldANSI = 124448, // 0x0001E620
  /// <summary>Bevel butt weld (ISO/BSI/DIN/GB).</summary>
  kBevelButtWeldISOBSIDINGB = 124449, // 0x0001E621
  /// <summary>Bevel groove weld (JIS).</summary>
  kBevelGrooveWeldJIS = 124450, // 0x0001E622
  /// <summary>U groove weld (ANSI).</summary>
  kUGrooveWeldANSI = 124451, // 0x0001E623
  /// <summary>U butt weld (ISO/BSI/DIN/GB).</summary>
  kUButtWeldISOBSIDINGB = 124452, // 0x0001E624
  /// <summary>U groove weld (JIS).</summary>
  kUGrooveWeldJIS = 124453, // 0x0001E625
  /// <summary>J groove weld (ANSI).</summary>
  kJGrooveWeldANSI = 124454, // 0x0001E626
  /// <summary>J butt weld (ISO/BSI/DIN/GB).</summary>
  kJButtWeldISOBSIDINGB = 124455, // 0x0001E627
  /// <summary>J groove weld (JIS).</summary>
  kJGrooveWeldJIS = 124456, // 0x0001E628
  /// <summary>Flare V groove weld (ANSI).</summary>
  kFlareVGrooveWeldANSI = 124457, // 0x0001E629
  /// <summary>Flare single V groove weld (JIS).</summary>
  kFlareSingleVGrooveWeldJIS = 124458, // 0x0001E62A
  /// <summary>Flare bevel groove weld (ANSI).</summary>
  kFlareBevelGrooveWeldANSI = 124459, // 0x0001E62B
  /// <summary>Flare single bevel groove weld (JIS).</summary>
  kFlareSingleBevelGrooveWeldJIS = 124460, // 0x0001E62C
  /// <summary>Nondestructive examinations (ANSI).</summary>
  kNondestructiveExaminationsANSI = 124461, // 0x0001E62D
  /// <summary>Nondestructive examinations (JIS).</summary>
  kNondestructiveExaminationsJIS = 124462, // 0x0001E62E
}
