// Decompiled with JetBrains decompiler
// Type: Inventor.AssetValueTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>types of asset values.</summary>
[Guid("3AE65B6E-DC37-4C41-9491-A1D93523B864")]
public enum AssetValueTypeEnum
{
  /// <summary>Asset value type that defines a Boolean value.</summary>
  kAssetValueTypeBoolean = 99329, // 0x00018401
  /// <summary>Asset value type that defines an integer value.</summary>
  kAssetValueTypeInteger = 99330, // 0x00018402
  /// <summary>Asset value type that defines a value and a list of valid choices.</summary>
  kAssetValueTypeChoice = 99331, // 0x00018403
  /// <summary>Asset value type that defines a float value.</summary>
  kAssetValueTypeFloat = 99332, // 0x00018404
  /// <summary>Asset value type that defines a String value.</summary>
  kAssetValueTypeString = 99333, // 0x00018405
  /// <summary>Asset value type that defines a filename value.</summary>
  kAssetValueTypeFilename = 99334, // 0x00018406
  /// <summary>Asset value type that defines a color value.</summary>
  kAssetValueTypeColor = 99335, // 0x00018407
  /// <summary>Asset value type that defines a texture.</summary>
  kAssetValueTextureType = 99336, // 0x00018408
  /// <summary>Asset value type that defines a reference value. This is for values that reference other assets.</summary>
  kAssetValueTypeReference = 99337, // 0x00018409
  /// <summary>Asset value type for a type not defined in the current enum list.</summary>
  kAssetValueUnknownType = 99338, // 0x0001840A
}
