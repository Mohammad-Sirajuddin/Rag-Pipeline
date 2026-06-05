// Decompiled with JetBrains decompiler
// Type: Inventor.DSGraphInterpolationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Type to indicate the interpolation type.</summary>
[Guid("8A62BA95-FB0D-40EF-BE50-DFF0ABC4DF6B")]
public enum DSGraphInterpolationTypeEnum
{
  /// <summary>linear ramp.</summary>
  kLinearRampInterpolationType = 96257, // 0x00017801
  /// <summary>cubic ramp.</summary>
  kCubicRampInterpolationType = 96258, // 0x00017802
  /// <summary>cycloid.</summary>
  kCycloidInterpolationType = 96259, // 0x00017803
  /// <summary>sine.</summary>
  kSineInterpolationType = 96260, // 0x00017804
  /// <summary>polynomial.</summary>
  kPolynomialInterpolationType = 96261, // 0x00017805
  /// <summary>harmonic.</summary>
  kHarmonicInterpolationType = 96262, // 0x00017806
  /// <summary>modified sine.</summary>
  kModifiedSineInterpolationType = 96263, // 0x00017807
  /// <summary>modified trapezoid.</summary>
  kModifiedTrapezoidInterpolationType = 96264, // 0x00017808
  /// <summary>spline.</summary>
  kSplineInterpolationType = 96265, // 0x00017809
  /// <summary>formula.</summary>
  kFormulaInterpolationType = 96266, // 0x0001780A
}
