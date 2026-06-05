// Decompiled with JetBrains decompiler
// Type: Inventor.ShellDirectionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum specifying the shell boundary relative to the part face.</summary>
[Guid("796E2726-2926-48C7-802A-5CAF83C3078D")]
public enum ShellDirectionEnum
{
  /// <summary>Offsets the shell wall to the part interior.</summary>
  kInsideShellDirection = 41217, // 0x0000A101
  /// <summary>Offsets the shell wall to the exterior of the part.</summary>
  kOutsideShellDirection = 41218, // 0x0000A102
  /// <summary>offsets the shell wall equal distances to inside and outside the part.</summary>
  kBothSidesShellDirection = 41219, // 0x0000A103
}
