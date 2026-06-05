// Decompiled with JetBrains decompiler
// Type: Inventor.MaterialRemovalModifierEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating material removal modifier types.</summary>
[Guid("EC66947C-802C-448E-B75B-4D563989E567")]
public enum MaterialRemovalModifierEnum
{
  /// <summary>Maximum material condition.</summary>
  kMaximumMaterialConditionModifier = 1,
  /// <summary>Least material condition.</summary>
  kLeastMaterialConditionModifier = 2,
  /// <summary>Projected tolerance zone.</summary>
  kProjectedToleranceZoneModifier = 4,
  /// <summary>Tangent plane.</summary>
  kTangentPlaneModifier = 8,
  /// <summary>Free state.</summary>
  kFreeStateModifier = 16, // 0x00000010
  /// <summary>Regardless of feature size.</summary>
  kRegardlessOfFeatureSizeModifier = 32, // 0x00000020
  /// <summary>Statistical tolerance.</summary>
  kStatisticalToleranceModifier = 64, // 0x00000040
  /// <summary>Between.</summary>
  kBetweenModifier = 128, // 0x00000080
  /// <summary>Diameter.</summary>
  kDiameterModifier = 256, // 0x00000100
  /// <summary>Envelope requirement.</summary>
  kEnvelopeRequirementModifier = 512, // 0x00000200
  /// <summary>Reciprocity.</summary>
  kReciprocityModifier = 1024, // 0x00000400
  /// <summary>Square.</summary>
  kSquareModifier = 2048, // 0x00000800
  /// <summary>Unequally disposed.</summary>
  kUnequallyDisposedModifier = 4096, // 0x00001000
  /// <summary>Continuous feature.</summary>
  kContinuousFeatureModifier = 8192, // 0x00002000
  /// <summary>Median feature.</summary>
  kMedianFeatureModifier = 16384, // 0x00004000
  /// <summary>From...to.</summary>
  kFromToModifier = 32768, // 0x00008000
}
