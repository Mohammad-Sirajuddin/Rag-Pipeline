// Decompiled with JetBrains decompiler
// Type: Inventor.BendPartTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Bend part types.</summary>
[Guid("2739D037-4FEA-4946-85D4-8C3728664577")]
public enum BendPartTypeEnum
{
  /// <summary>Bend part defined by arc length and angle.</summary>
  kArcLengthAndAngleBendPart = 83457, // 0x00014601
  /// <summary>Bend part defined by radius and angle.</summary>
  kRadiusAndAngleBendPart = 83458, // 0x00014602
  /// <summary>Bend part defined by radius and arc length.</summary>
  kRadiusAndArcLengthBendPart = 83459, // 0x00014603
}
