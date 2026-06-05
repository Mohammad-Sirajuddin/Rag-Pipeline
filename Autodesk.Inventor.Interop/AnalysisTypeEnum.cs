// Decompiled with JetBrains decompiler
// Type: Inventor.AnalysisTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the analysis type.</summary>
[Guid("5560D083-29DA-40AE-BD02-C44C77E53EAE")]
public enum AnalysisTypeEnum
{
  /// <summary>No analysis.</summary>
  kNoAnalysis = 73985, // 0x00012101
  /// <summary>Cross section analysis.</summary>
  kCrossSectionAnalysis = 73986, // 0x00012102
  /// <summary>Curvature analysis.</summary>
  kCurvatureAnalysis = 73987, // 0x00012103
  /// <summary>Draft analysis.</summary>
  kDraftAnalysis = 73988, // 0x00012104
  /// <summary>Surface analysis.</summary>
  kSurfaceAnalysis = 73989, // 0x00012105
  /// <summary>Zebra analysis.</summary>
  kZebraAnalysis = 73990, // 0x00012106
}
