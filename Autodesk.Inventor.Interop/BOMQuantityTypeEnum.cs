// Decompiled with JetBrains decompiler
// Type: Inventor.BOMQuantityTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>BOM quantity types.</summary>
[Guid("10260AFB-A08C-4530-9A13-C46AE2EDBEFB")]
public enum BOMQuantityTypeEnum
{
  /// <summary>The quantity is determined by each item.</summary>
  kEachBOMQuantity = 52225, // 0x0000CC01
  /// <summary>The quantity is determined by a referenced parameter.</summary>
  kParameterBOMQuantity = 52226, // 0x0000CC02
}
