// Decompiled with JetBrains decompiler
// Type: Inventor.AngleConstraintSolutionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the types of geometry that can be inferred from different faces.</summary>
[Guid("082C501F-1830-4281-A92D-1B2E747525A5")]
public enum AngleConstraintSolutionTypeEnum
{
  /// <summary>Directed solution.</summary>
  kDirectedSolution = 78593, // 0x00013301
  /// <summary>Undirected solution.</summary>
  kUndirectedSolution = 78594, // 0x00013302
  /// <summary>Reference vector solution.</summary>
  kReferenceVectorSolution = 78595, // 0x00013303
}
