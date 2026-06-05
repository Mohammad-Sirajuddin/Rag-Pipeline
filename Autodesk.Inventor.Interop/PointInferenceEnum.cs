// Decompiled with JetBrains decompiler
// Type: Inventor.PointInferenceEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the enumerations of the PointInfernece object.</summary>
[Guid("6886F156-F98E-4287-BF33-F63CB776B6B2")]
public enum PointInferenceEnum
{
  /// <summary>Inference point at an intersection.</summary>
  kPtAtIntersection = 22273, // 0x00005701
  /// <summary>Inference point on a curve.</summary>
  kPtOnCurve = 22274, // 0x00005702
  /// <summary>Inference point on a point.</summary>
  kPtOnPt = 22275, // 0x00005703
  /// <summary>Inference point at the midpoint of an object.</summary>
  kPtAtMidPoint = 22276, // 0x00005704
}
