// Decompiled with JetBrains decompiler
// Type: Inventor.DraftingStandardEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Drafting Standards currently known to Inventor.</summary>
[Guid("575F2832-2B6A-11D4-B7A8-0060B0F159EF")]
public enum DraftingStandardEnum
{
  /// <summary>Specifies the use of the default setting.</summary>
  kDefault_DraftingStandard = 9729, // 0x00002601
  /// <summary>Catch-all placeholder. Not typically used.</summary>
  kOther_DraftingStandard = 9730, // 0x00002602
  /// <summary>ANSI Drafting Standard.</summary>
  kANSI_DraftingStandard = 9731, // 0x00002603
  /// <summary>BSI Drafting Standard.</summary>
  kBSI_DraftingStandard = 9732, // 0x00002604
  /// <summary>DIN Drafting Standard.</summary>
  kDIN_DraftingStandard = 9733, // 0x00002605
  /// <summary>GB Drafting Standard.</summary>
  kGB_DraftingStandard = 9734, // 0x00002606
  /// <summary>ISO Drafting Standard.</summary>
  kISO_DraftingStandard = 9735, // 0x00002607
  /// <summary>JIS Drafting Standard.</summary>
  kJIS_DraftingStandard = 9736, // 0x00002608
  /// <summary>GOST Drafting Standard.</summary>
  kGOST_DraftingStandard = 9737, // 0x00002609
  /// <summary>Legacy BSI drafting standard: BS 308 - 1990.</summary>
  kLegacyBSI_DraftingStandard = 9738, // 0x0000260A
  /// <summary>Legacy DIN drafting standard: DIN ISO 1302 - 1992.</summary>
  kLegacyDIN_DraftingStandard = 9739, // 0x0000260B
  /// <summary>Legacy GB drafting standard: GB/T 131 – 93.</summary>
  kLegacyGB_DraftingStandard = 9740, // 0x0000260C
  /// <summary>Legacy ISO drafting standard: ISO 1302 -1978.</summary>
  kLegacyISO_DraftingStandard = 9741, // 0x0000260D
  /// <summary>Legacy JIS drafting standard: JIS B 0031 - 1994.</summary>
  kLegacyJIS_DraftingStandard = 9742, // 0x0000260E
}
