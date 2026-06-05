// Decompiled with JetBrains decompiler
// Type: Inventor.BIMDuctSystemTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>BIM Duct System Types.</summary>
[Guid("A31F186F-B321-4F2D-8E67-C53767B3F127")]
public enum BIMDuctSystemTypeEnum
{
  /// <summary>Exhaust Duct System Type.</summary>
  kExhaustDuctSystemType = 93089, // 0x00016BA1
  /// <summary>Other Duct System Type.</summary>
  kOtherDuctSystemType = 93090, // 0x00016BA2
  /// <summary>Return Duct System Type.</summary>
  kReturnDuctSystemType = 93091, // 0x00016BA3
  /// <summary>Supply Duct System Type.</summary>
  kSupplyDuctSystemType = 93092, // 0x00016BA4
  /// <summary>Undefined Duct System Type.</summary>
  kUndefinedDuctSystemType = 93093, // 0x00016BA5
}
