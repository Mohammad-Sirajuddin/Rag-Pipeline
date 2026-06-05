// Decompiled with JetBrains decompiler
// Type: Inventor.LoftConditionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the loft condition.</summary>
[Guid("1C08C10F-8357-49BD-9E14-C6FA66892012")]
public enum LoftConditionEnum
{
  /// <summary>Free loft condition.</summary>
  kFreeLoftCondition = 34305, // 0x00008601
  /// <summary>Tangent loft condition.</summary>
  kTangentLoftCondition = 34306, // 0x00008602
  /// <summary>Angle loft condition.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kAngleLoftCondition = 34307, // 0x00008603
  /// <summary>Direction loft condition.</summary>
  kDirectionLoftCondition = 34307, // 0x00008603
  /// <summary>Smooth loft condition.</summary>
  kSmoothLoftCondition = 34308, // 0x00008604
  /// <summary>Sharp point loft condition.</summary>
  kSharpPointLoftCondition = 34309, // 0x00008605
  /// <summary>Tangent to plane loft condition.</summary>
  kTangentToPlaneLoftCondition = 34310, // 0x00008606
}
