// Decompiled with JetBrains decompiler
// Type: Inventor.SketchConstraintInferenceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating constraint Inference types.</summary>
[Guid("18EBF4A3-8625-46B1-AC0C-46864368392C")]
public enum SketchConstraintInferenceTypeEnum
{
  /// <summary>Coincident interferece.</summary>
  kCoincidentInference = 1,
  /// <summary>Horizontal Inference.</summary>
  kHorizontalInference = 2,
  /// <summary>Intersection Inference.</summary>
  kIntersectionInference = 4,
  /// <summary>Mid point Inference.</summary>
  kMidPointInference = 8,
  /// <summary>On curve Inference.</summary>
  kOnCurveInference = 16, // 0x00000010
  /// <summary>Parallel Inference.</summary>
  kParallelInference = 32, // 0x00000020
  /// <summary>Perpendicular Inference.</summary>
  kPerpendicularInference = 64, // 0x00000040
  /// <summary>Tangent Inference.</summary>
  kTangentInference = 128, // 0x00000080
  /// <summary>Vertical Inference.</summary>
  kVerticalInference = 256, // 0x00000100
}
