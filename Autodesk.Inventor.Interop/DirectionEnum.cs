// Decompiled with JetBrains decompiler
// Type: Inventor.DirectionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying feature direction orientations.</summary>
[Guid("2C167873-83FF-11D4-8DDB-0010B541CAA8")]
public enum DirectionEnum
{
  /// <summary>Outward (positive normal) direction.</summary>
  kOutwardDirection = 769, // 0x00000301
  /// <summary>Inward (negative normal) direction.</summary>
  kInwardDirection = 770, // 0x00000302
  /// <summary>Both directions.</summary>
  kBothDirections = 771, // 0x00000303
}
