// Decompiled with JetBrains decompiler
// Type: Inventor.PropertyTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PropertyType.</summary>
[Guid("DBB8B8AE-49B3-40FC-B026-93F1EA5BF922")]
public enum PropertyTypeEnum
{
  /// <summary>File property.</summary>
  kFileProperty = 45569, // 0x0000B201
  /// <summary>Custom property.</summary>
  kCustomProperty = 45570, // 0x0000B202
  /// <summary>Filename property.</summary>
  kFilenamePartsListProperty = 45571, // 0x0000B203
  /// <summary>Item property.</summary>
  kItemPartsListProperty = 45572, // 0x0000B204
  /// <summary>Mass property.</summary>
  kMassPartsListProperty = 45573, // 0x0000B205
  /// <summary>Material property.</summary>
  kMaterialPartsListProperty = 45574, // 0x0000B206
  /// <summary>Quantity property.</summary>
  kQuantityPartsListProperty = 45575, // 0x0000B207
  /// <summary>Base Quantity property.</summary>
  kBaseQuantityPartsListProperty = 45576, // 0x0000B208
  /// <summary>Base Unit property.</summary>
  kBaseUnitPartsListProperty = 45577, // 0x0000B209
  /// <summary>Item Quantity property.</summary>
  kItemQuantityPartsListProperty = 45578, // 0x0000B20A
  /// <summary>Unit Quantity property.</summary>
  kUnitQuantityPartsListProperty = 45579, // 0x0000B20B
  /// <summary>Volume property.</summary>
  kVolumePartsListProperty = 45580, // 0x0000B20C
  /// <summary>Model State property.</summary>
  kModelStatePartsListProperty = 45581, // 0x0000B20D
}
