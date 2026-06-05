// Decompiled with JetBrains decompiler
// Type: Inventor.SystemOfMeasureEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Type of the Measurement System (Metric, English, etc.).</summary>
[Guid("50131E62-D297-11D3-B7A0-0060B0F159EF")]
public enum SystemOfMeasureEnum
{
  /// <summary>Installed, default system in use for this user.</summary>
  kDefaultSystemOfMeasure = 8961, // 0x00002301
  /// <summary>Metric system of measure.</summary>
  kMetricSystemOfMeasure = 8962, // 0x00002302
  /// <summary>English system of measure.</summary>
  kEnglishSystemOfMeasure = 8963, // 0x00002303
}
