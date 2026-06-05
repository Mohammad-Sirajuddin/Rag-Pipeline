// Decompiled with JetBrains decompiler
// Type: Inventor.iComponentColumnTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum for the table column type.</summary>
[Guid("2FA160A1-35AC-4B61-9295-4A4E6D2593E8")]
public enum iComponentColumnTypeEnum
{
  /// <summary>Member Name column.</summary>
  kMemberNameColumn = 88065, // 0x00015801
  /// <summary>Bom structure column.</summary>
  kBOMStructureColumn = 88066, // 0x00015802
  /// <summary>Bom quantity column.</summary>
  kBOMQuantityColumn = 88067, // 0x00015803
  /// <summary>File property column.</summary>
  kFilePropertyColumn = 88068, // 0x00015804
  /// <summary>Parameter value column.</summary>
  kParameterValueColumn = 88069, // 0x00015805
  /// <summary>Exclusion column.</summary>
  kExclusionColumn = 88070, // 0x00015806
  /// <summary>iComponent TableReplace Column.</summary>
  kiComponentTableReplaceColumn = 88071, // 0x00015807
  /// <summary>iFeature TableReplace column.</summary>
  kiFeatureTableReplaceColumn = 88072, // 0x00015808
  /// <summary>Grounded column.</summary>
  kGroundedColumn = 88073, // 0x00015809
  /// <summary>Adaptive column.</summary>
  kAdaptiveColumn = 88074, // 0x0001580A
  /// <summary>iMate MatchingName column.</summary>
  kiMateMatchingNameColumn = 88075, // 0x0001580B
  /// <summary>iMate MatchingList column.</summary>
  kiMateMatchingListColumn = 88076, // 0x0001580C
  /// <summary>iMate SeqienceNumber column.</summary>
  kiMateSequenceNumberColumn = 88077, // 0x0001580D
  /// <summary>Flat pattern orientation column.</summary>
  kFlatPatternOrientationColumn = 88078, // 0x0001580E
  /// <summary>Flat pattern bend order column.</summary>
  kFlatPatternBendOrderColumn = 88079, // 0x0001580F
  /// <summary>SheetMetal rule column.</summary>
  kSheetMetalRuleColumn = 88080, // 0x00015810
  /// <summary>SheetMetal unfold Column.</summary>
  kSheetMetalUnfoldColumn = 88081, // 0x00015811
  /// <summary>Thread type column.</summary>
  kThreadTypeColumn = 88082, // 0x00015812
  /// <summary>Thread designation column.</summary>
  kThreadDesignationColumn = 88083, // 0x00015813
  /// <summary>Thread class column.</summary>
  kThreadClassColumn = 88084, // 0x00015814
  /// <summary>Thread direction column.</summary>
  kThreadDirectionColumn = 88085, // 0x00015815
  /// <summary>Thread pipe diameter column.</summary>
  kThreadPipeDiameterColumn = 88086, // 0x00015816
  /// <summary>Unknown column.</summary>
  kUnknownColumn = 88087, // 0x00015817
}
