// Decompiled with JetBrains decompiler
// Type: Inventor.SketchGeometricConstraintTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating constraint types.</summary>
[Guid("13A880C0-B66C-4D59-92EB-29A891992848")]
public enum SketchGeometricConstraintTypeEnum
{
  /// <summary>Coincident constraint.</summary>
  kCoincident = 1,
  /// <summary>Concentric constraint.</summary>
  kConcentric = 2,
  /// <summary>Colinear constraint.</summary>
  kColinear = 4,
  /// <summary>Equal constraint.</summary>
  kEqual = 8,
  /// <summary>Fix constraint.</summary>
  kFix = 16, // 0x00000010
  /// <summary>Horizontal constraint.</summary>
  kHorizontal = 32, // 0x00000020
  /// <summary>Parallel constraint.</summary>
  kParallel = 64, // 0x00000040
  /// <summary>Perpenticular constraint.</summary>
  kPerpendicular = 128, // 0x00000080
  /// <summary>Smooth constraint.</summary>
  kSmooth = 256, // 0x00000100
  /// <summary>Symmetric constraint.</summary>
  kSymmetric = 512, // 0x00000200
  /// <summary>Tangent constraint.</summary>
  kTangent = 1024, // 0x00000400
  /// <summary>Vertical constraint.</summary>
  kVertical = 2048, // 0x00000800
}
