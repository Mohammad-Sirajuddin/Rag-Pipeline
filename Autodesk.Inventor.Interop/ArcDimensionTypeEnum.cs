// Decompiled with JetBrains decompiler
// Type: Inventor.ArcDimensionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of arc dimension.</summary>
[Guid("2CC2CD2E-CCD5-4749-BC7E-A3312F29C1A9")]
public enum ArcDimensionTypeEnum
{
  /// <summary>Arc radial dimension type.</summary>
  kRadialArcDimension = 65537, // 0x00010001
  /// <summary>Arc diametric dimension type.</summary>
  kDiametricArcDimension = 65538, // 0x00010002
  /// <summary>Arc angle dimension type.</summary>
  kAngleArcDimension = 65539, // 0x00010003
  /// <summary>Arc length dimension type.</summary>
  kArcLengthArcDimension = 65540, // 0x00010004
  /// <summary>Arc chord length dimension type.</summary>
  kChordLengthArcDimension = 65541, // 0x00010005
}
