// Decompiled with JetBrains decompiler
// Type: Inventor.LightTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Coordinate space in which light direction (and position if applicable) is defined.</summary>
[Guid("745C4603-DFCE-4852-860E-B61D78CABBD7")]
public enum LightTypeEnum
{
  /// <summary>Light defined in model (world) space.</summary>
  kModelSpaceLight = 52993, // 0x0000CF01
  /// <summary>Light defined in eye (camera) space.</summary>
  kViewSpaceLight = 52994, // 0x0000CF02
  /// <summary>Light defined in Ground Plane (ViewCube) space.</summary>
  kGroundPlaneSpaceLight = 52995, // 0x0000CF03
}
