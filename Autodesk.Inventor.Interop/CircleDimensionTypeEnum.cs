// Decompiled with JetBrains decompiler
// Type: Inventor.CircleDimensionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of circle dimension.</summary>
[Guid("12A9957E-6950-4685-93AB-58F2ECED4658")]
public enum CircleDimensionTypeEnum
{
  /// <summary>Circle diametric dimension type.</summary>
  kDiametricCircleDimension = 65793, // 0x00010101
  /// <summary>Circle radial dimension type.</summary>
  kRadialCircleDimension = 65794, // 0x00010102
}
