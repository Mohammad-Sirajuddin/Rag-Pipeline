// Decompiled with JetBrains decompiler
// Type: Inventor.WorkAxisDefinitionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identitfying work axis definition types.</summary>
[Guid("28DD48D7-8D70-11D4-8DDE-0010B541CAA8")]
public enum WorkAxisDefinitionEnum
{
  /// <summary>Line work axis definition.</summary>
  kLineWorkAxis = 12545, // 0x00003101
  /// <summary>Two plane work axis definition.</summary>
  kTwoPlanesWorkAxis = 12546, // 0x00003102
  /// <summary>Two point work axis definition.</summary>
  kTwoPointsWorkAxis = 12547, // 0x00003103
  /// <summary>Revolved face work axis definition.</summary>
  kRevolvedFaceWorkAxis = 12548, // 0x00003104
  /// <summary>Point and plane work axis definition.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kPointAndPlaneWorkAxis = 12549, // 0x00003105
  /// <summary>Line and plane work axis definition.</summary>
  kLineAndPlaneWorkAxis = 12550, // 0x00003106
  /// <summary>Fixed work axis definition.</summary>
  kFixedWorkAxis = 12551, // 0x00003107
  /// <summary>Assembly work axis definition.</summary>
  kAssemblyWorkAxis = 12552, // 0x00003108
  /// <summary>Point and surface work axis definition.</summary>
  kNormalToSurfaceWorkAxis = 12553, // 0x00003109
  /// <summary>Line and point work axis definition.</summary>
  kLineAndPointWorkAxis = 12554, // 0x0000310A
  /// <summary>Analytic edge work axis definition.</summary>
  kAnalyticEdgeWorkAxis = 12555, // 0x0000310B
}
