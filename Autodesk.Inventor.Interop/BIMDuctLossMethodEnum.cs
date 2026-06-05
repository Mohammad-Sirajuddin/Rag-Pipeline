// Decompiled with JetBrains decompiler
// Type: Inventor.BIMDuctLossMethodEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Duct Loss Method Types.</summary>
[Guid("A8FD44A7-22D9-4C9E-827C-579B8839DFA0")]
public enum BIMDuctLossMethodEnum
{
  /// <summary>None Duct Loss Method Type.</summary>
  kNoneDuctLossMethodType = 93121, // 0x00016BC1
  /// <summary>K Coefficient Duct Loss Method Type.</summary>
  kKCoefficientDuctLossMethodType = 93122, // 0x00016BC2
  /// <summary>Specific Loss Duct Loss Method Type.</summary>
  kSpecificLossDuctLossMethodType = 93123, // 0x00016BC3
}
