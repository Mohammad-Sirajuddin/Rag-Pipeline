// Decompiled with JetBrains decompiler
// Type: Inventor.ContainmentEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying containment of a point.</summary>
[Guid("F9280529-43AC-4FF2-B7EF-38340A85350C")]
public enum ContainmentEnum
{
  /// <summary>Unknown.</summary>
  kUnknownContainment = 30977, // 0x00007901
  /// <summary>Inside.</summary>
  kInsideContainment = 30978, // 0x00007902
  /// <summary>On.</summary>
  kOnContainment = 30979, // 0x00007903
  /// <summary>Outside.</summary>
  kOutsideContainment = 30980, // 0x00007904
}
