// Decompiled with JetBrains decompiler
// Type: Inventor.AssetTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>types of assets.</summary>
[Guid("A65DABCF-BC77-4061-94F2-3E2193233A69")]
public enum AssetTypeEnum
{
  /// <summary>Appearance asset.</summary>
  kAssetTypeAppearance = 99073, // 0x00018301
  /// <summary>Material asset.</summary>
  kAssetTypeMaterial = 99074, // 0x00018302
  /// <summary>Physical properties asset.</summary>
  kAssetTypePhysicalProperties = 99075, // 0x00018303
  /// <summary>Asset Type that is currently undefined in the enum list.</summary>
  kAssetTypeUnknown = 99076, // 0x00018304
}
