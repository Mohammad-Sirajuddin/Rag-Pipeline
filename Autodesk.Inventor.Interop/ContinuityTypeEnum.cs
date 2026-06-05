// Decompiled with JetBrains decompiler
// Type: Inventor.ContinuityTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the Continuity Type for edge set.</summary>
[Guid("4405A3F0-2816-449B-85E7-1053645972D7")]
public enum ContinuityTypeEnum
{
  /// <summary>The Tangent continuity.</summary>
  kTangentContinuity = 61953, // 0x0000F201
  /// <summary>The Curvature continuity.</summary>
  kCurvatureContinuity = 61954, // 0x0000F202
}
