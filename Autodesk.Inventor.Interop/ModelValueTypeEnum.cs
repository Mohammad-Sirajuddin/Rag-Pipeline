// Decompiled with JetBrains decompiler
// Type: Inventor.ModelValueTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Settings for computing model value of a parameter.</summary>
[Guid("8D7533C1-A7DC-4712-A7D0-099AA138C836")]
public enum ModelValueTypeEnum
{
  /// <summary>Use Nominal value.</summary>
  kNominalValue = 31489, // 0x00007B01
  /// <summary>Use Lower Tolerance value.</summary>
  kLowerValue = 31490, // 0x00007B02
  /// <summary>Use Upper Tolerance value.</summary>
  kUpperValue = 31491, // 0x00007B03
  /// <summary>Use Median Tolerance value.</summary>
  kMedianValue = 31492, // 0x00007B04
}
