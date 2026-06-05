// Decompiled with JetBrains decompiler
// Type: Inventor.AssetTextureTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>types of textures.</summary>
[Guid("0925BA82-7BE2-4BF5-ABC5-3C97368F41E3")]
public enum AssetTextureTypeEnum
{
  /// <summary>Checkered type of texture.</summary>
  kTextureTypeChecker = 99585, // 0x00018501
  /// <summary>Gradient type of texture.</summary>
  kTextureTypeGradient = 99586, // 0x00018502
  /// <summary>Tile type of texture.</summary>
  kTextureTypeTile = 99587, // 0x00018503
  /// <summary>Bitmap type of texture.</summary>
  kTextureTypeBitmap = 99588, // 0x00018504
  /// <summary>Marble type of texture.</summary>
  kTextureTypeMarble = 99589, // 0x00018505
  /// <summary>Noise type of texture.</summary>
  kTextureTypeNoise = 99590, // 0x00018506
  /// <summary>Speckle type of texture.</summary>
  kTextureTypeSpeckle = 99591, // 0x00018507
  /// <summary>Wave type of texture.</summary>
  kTextureTypeWave = 99592, // 0x00018508
  /// <summary>Wood type of texture.</summary>
  kTextureTypeWood = 99593, // 0x00018509
  /// <summary>Type returned when the type is not current defined in the enum list.</summary>
  kTextureTypeUnknown = 99594, // 0x0001850A
}
