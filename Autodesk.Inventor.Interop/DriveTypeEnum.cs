// Decompiled with JetBrains decompiler
// Type: Inventor.DriveTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum used to define the drive type.</summary>
[Guid("EABB5390-57A9-4CE5-B3C4-FB36B87AA23A")]
public enum DriveTypeEnum
{
  /// <summary>Angle.</summary>
  kDriveAngleType = 100865, // 0x00018A01
  /// <summary>Linear Position.</summary>
  kDriveLinearPositionType = 100866, // 0x00018A02
  /// <summary>Offset.</summary>
  kDriveOffsetType = 100867, // 0x00018A03
  /// <summary>Angular Position.</summary>
  kDriveAngularPositionType = 100868, // 0x00018A04
}
