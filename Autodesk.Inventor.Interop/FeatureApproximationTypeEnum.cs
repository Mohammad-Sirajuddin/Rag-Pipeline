// Decompiled with JetBrains decompiler
// Type: Inventor.FeatureApproximationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the feature approximation type of a thicken feature.</summary>
[Guid("C08F2078-986C-4043-A70B-643FA906968B")]
public enum FeatureApproximationTypeEnum
{
  /// <summary>No approximation type.</summary>
  kNoApproximation = 60673, // 0x0000ED01
  /// <summary>Mean approximation type.</summary>
  kMeanApproximation = 60674, // 0x0000ED02
  /// <summary>Never too thick approximation type.</summary>
  kNeverTooThickApproximation = 60675, // 0x0000ED03
  /// <summary>Never too thin approximation type.</summary>
  kNeverTooThinApproximation = 60676, // 0x0000ED04
}
