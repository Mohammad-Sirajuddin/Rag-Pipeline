// Decompiled with JetBrains decompiler
// Type: Inventor.CoordinateSystemTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the coordinate system type.</summary>
[Guid("7AC3EF60-22F5-49F7-ADE8-601D3280BBE0")]
public enum CoordinateSystemTypeEnum
{
  /// <summary>Cartesian coordinate system type.</summary>
  kCartesian = 98561, // 0x00018101
  /// <summary>Polar coordinate system type.</summary>
  kPolar = 98562, // 0x00018102
  /// <summary>Cylindrical coordinate system type.</summary>
  kCylindrical = 98563, // 0x00018103
  /// <summary>Spherical coordinate system type.</summary>
  kSpherical = 98564, // 0x00018104
}
