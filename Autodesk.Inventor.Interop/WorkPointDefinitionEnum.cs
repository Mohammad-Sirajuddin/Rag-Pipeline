// Decompiled with JetBrains decompiler
// Type: Inventor.WorkPointDefinitionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying work point definition types.</summary>
[Guid("28DD48D9-8D70-11D4-8DDE-0010B541CAA8")]
public enum WorkPointDefinitionEnum
{
  /// <summary>Three plane work point definition.</summary>
  kThreePlanesWorkPoint = 12801, // 0x00003201
  /// <summary>Two line work point definition.</summary>
  kTwoLinesWorkPoint = 12802, // 0x00003202
  /// <summary>Line and face work point definition.</summary>
  kLineAndFaceWorkPoint = 12803, // 0x00003203
  /// <summary>Point work point definition.</summary>
  kPointWorkPoint = 12804, // 0x00003204
  /// <summary>Midpoint work point definition.</summary>
  kMidPointWorkPoint = 12805, // 0x00003205
  /// <summary>Fixed work point definition.</summary>
  kFixedWorkPoint = 12806, // 0x00003206
  /// <summary>Curve and entity work point definition.</summary>
  kCurveAndEntityWorkPoint = 12807, // 0x00003207
  /// <summary>Assembly work point definition.</summary>
  kAssemblyWorkPoint = 12808, // 0x00003208
  /// <summary>Non linear edge work point definition.</summary>
  kNonLinearEdgeWorkPoint = 12809, // 0x00003209
  /// <summary>Torus center point work point definition.</summary>
  kTorusCenterPointWorkPoint = 12810, // 0x0000320A
  /// <summary>Edge, Edge Loop or Edges centroid work point definition.</summary>
  kCentroidWorkPoint = 12811, // 0x0000320B
  /// <summary>Sphere center point work point definition.</summary>
  kSphereCenterPointWorkPoint = 12812, // 0x0000320C
}
