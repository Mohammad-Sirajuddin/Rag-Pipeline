// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyJointTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the assembly joint type.</summary>
[Guid("296FA412-77F6-47C4-9C4A-58F9FFB48B0B")]
public enum AssemblyJointTypeEnum
{
  /// <summary>Rigid Joint.</summary>
  kRigidJointType = 102401, // 0x00019001
  /// <summary>Rotational Joint.</summary>
  kRotationalJointType = 102402, // 0x00019002
  /// <summary>Slide Joint.</summary>
  kSlideJointType = 102403, // 0x00019003
  /// <summary>Cylindrical Joint.</summary>
  kCylindricalJointType = 102404, // 0x00019004
  /// <summary>Plannar Joint.</summary>
  kPlanarJointType = 102405, // 0x00019005
  /// <summary>Ball Joint.</summary>
  kBallJointType = 102406, // 0x00019006
}
