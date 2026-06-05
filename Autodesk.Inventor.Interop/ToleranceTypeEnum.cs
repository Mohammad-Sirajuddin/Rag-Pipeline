// Decompiled with JetBrains decompiler
// Type: Inventor.ToleranceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Tolerance Types.</summary>
[Guid("39807315-0A55-43E4-BC42-A279FE25C46A")]
public enum ToleranceTypeEnum
{
  /// <summary>Standard Tolerance.</summary>
  kDefaultTolerance = 31233, // 0x00007A01
  /// <summary>Tolerance Type Override.</summary>
  kOverrideTolerance = 31234, // 0x00007A02
  /// <summary>Symmetric Tolerance.</summary>
  kSymmetricTolerance = 31235, // 0x00007A03
  /// <summary>Deviation Tolerance.</summary>
  kDeviationTolerance = 31236, // 0x00007A04
  /// <summary>Limits-Stacked Tolerance.</summary>
  kLimitsStackedTolerance = 31237, // 0x00007A05
  /// <summary>Limit Linear Tolerance.</summary>
  kLimitLinearTolerance = 31238, // 0x00007A06
  /// <summary>MAX Tolerance.</summary>
  kMaxTolerance = 31239, // 0x00007A07
  /// <summary>MIN Tolerance.</summary>
  kMinTolerance = 31240, // 0x00007A08
  /// <summary>Limits/Fits-Stacked Tolerance.</summary>
  kLimitsFitsStackedTolerance = 31241, // 0x00007A09
  /// <summary>Limits/Fits-Linear Tolerance.</summary>
  kLimitsFitsLinearTolerance = 31242, // 0x00007A0A
  /// <summary>Limits/Fits-Show Size Tolerance.</summary>
  kLimitsFitsShowSizeTolerance = 31243, // 0x00007A0B
  /// <summary>Limits/Fits-Show Tolerance.</summary>
  kLimitsFitsShowTolerance = 31244, // 0x00007A0C
  /// <summary>Basic Tolerance.</summary>
  kBasicTolerance = 31245, // 0x00007A0D
  /// <summary>ReferenceTolerance.</summary>
  kReferenceTolerance = 31246, // 0x00007A0E
}
