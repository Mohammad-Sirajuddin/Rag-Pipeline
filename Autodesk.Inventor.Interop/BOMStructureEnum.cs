// Decompiled with JetBrains decompiler
// Type: Inventor.BOMStructureEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>BOM structure types.</summary>
[Guid("7C5A0BCF-3BCF-4B9E-97FF-CC90751155E0")]
public enum BOMStructureEnum
{
  /// <summary>The default structure type.</summary>
  kDefaultBOMStructure = 51969, // 0x0000CB01
  /// <summary>The normal structure type.</summary>
  kNormalBOMStructure = 51970, // 0x0000CB02
  /// <summary>The phantom structure type.</summary>
  kPhantomBOMStructure = 51971, // 0x0000CB03
  /// <summary>The reference structure type.</summary>
  kReferenceBOMStructure = 51972, // 0x0000CB04
  /// <summary>The purchased structure type.</summary>
  kPurchasedBOMStructure = 51973, // 0x0000CB05
  /// <summary>The inseparable structure type.</summary>
  kInseparableBOMStructure = 51974, // 0x0000CB06
  /// <summary>The structure type varies amongst references.</summary>
  kVariesBOMStructure = 51975, // 0x0000CB07
}
