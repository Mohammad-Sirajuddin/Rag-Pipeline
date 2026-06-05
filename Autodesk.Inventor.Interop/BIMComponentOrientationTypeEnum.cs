// Decompiled with JetBrains decompiler
// Type: Inventor.BIMComponentOrientationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Orientation Type of BIM Component.</summary>
[Guid("21CED621-4134-48CE-89D1-86B04B98F680")]
public enum BIMComponentOrientationTypeEnum
{
  /// <summary>ViewCube.</summary>
  kViewCubeOrientationType = 103681, // 0x00019501
  /// <summary>Model Origin.</summary>
  kModelOriginOrientationType = 103682, // 0x00019502
  /// <summary>User Coordinate System.</summary>
  kUserCoordinateSystemOrientationType = 103683, // 0x00019503
}
