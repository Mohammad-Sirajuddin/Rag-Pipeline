// Decompiled with JetBrains decompiler
// Type: Inventor.MeasureTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of measurement.</summary>
[Guid("C28142AA-F4C5-4527-A7E3-D14822805D74")]
public enum MeasureTypeEnum
{
  /// <summary>Linear measurement.</summary>
  kDistanceMeasure = 72705, // 0x00011C01
  /// <summary>Angular measurement.</summary>
  kAngleMeasure = 72706, // 0x00011C02
}
