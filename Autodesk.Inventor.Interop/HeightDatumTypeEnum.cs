// Decompiled with JetBrains decompiler
// Type: Inventor.HeightDatumTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the constants used to specify how the height of a distance extent flange is calculated.</summary>
[Guid("14C75A12-B5D4-4961-A433-99D7CEDB6490")]
public enum HeightDatumTypeEnum
{
  /// <summary>Outer height datum type.</summary>
  kHeightDatumOuter = 75521, // 0x00012701
  /// <summary>Inner height datum type.</summary>
  kHeightDatumInner = 75522, // 0x00012702
  /// <summary>Tangent height datum type.</summary>
  kHeightDatumTangent = 75523, // 0x00012703
  /// <summary>Outer-ortho height datum type.</summary>
  kHeightDatumOuterOrtho = 75524, // 0x00012704
  /// <summary>Inner-ortho height datum type.</summary>
  kHeightDatumInnerOrtho = 75525, // 0x00012705
}
