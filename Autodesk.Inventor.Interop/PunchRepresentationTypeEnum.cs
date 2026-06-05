// Decompiled with JetBrains decompiler
// Type: Inventor.PunchRepresentationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Punch representation types.</summary>
[Guid("C012B19E-2122-4A88-A67C-9F2533BC8211")]
public enum PunchRepresentationTypeEnum
{
  /// <summary>Default represtntation type.</summary>
  kDefaultPunchRepresentation = 64513, // 0x0000FC01
  /// <summary>Formed feature type.</summary>
  kFormedFeaturePunchRepresentation = 64514, // 0x0000FC02
  /// <summary>2D sketch feature type.</summary>
  k2DSketchPunchRepresentation = 64515, // 0x0000FC03
  /// <summary>Center mark type.</summary>
  kCentermarkPunchRepresentation = 64516, // 0x0000FC04
  /// <summary>2D Sketch and center mark type.</summary>
  k2DSketchAndCenterMarkPunchRepresentation = 64517, // 0x0000FC05
}
