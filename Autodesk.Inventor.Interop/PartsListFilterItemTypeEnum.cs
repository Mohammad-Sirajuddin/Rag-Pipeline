// Decompiled with JetBrains decompiler
// Type: Inventor.PartsListFilterItemTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the parts list filter types.</summary>
[Guid("E427DB84-30A9-4B32-AD19-A84C6251DE9C")]
public enum PartsListFilterItemTypeEnum
{
  /// <summary>Assembly view representation filter item.</summary>
  kAssemblyViewRepresentationFilterItem = 125953, // 0x0001EC01
  /// <summary>Ballooned items only filter item.</summary>
  kBalloonedItemsOnlyFilterItem = 125954, // 0x0001EC02
  /// <summary>Item number range filter item.</summary>
  kItemNumberRangeFilterItem = 125955, // 0x0001EC03
  /// <summary>Purchased items filter item.</summary>
  kPurchasedItemsFilterItem = 125956, // 0x0001EC04
  /// <summary>Standard content filter item.</summary>
  kStandardContentFilterItem = 125957, // 0x0001EC05
}
