// Decompiled with JetBrains decompiler
// Type: Inventor.SolutionNatureEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Type that characterizes the result of a solution search.</summary>
[Guid("5DF86046-6B16-11D3-B794-0060B0F159EF")]
public enum SolutionNatureEnum
{
  /// <summary>Could not determine a solution strategy.</summary>
  kUnknownSolutionNature,
  /// <summary>There is just the one solution.</summary>
  kUniqueSolution,
  /// <summary>There are distinctly many, equally good solutions.</summary>
  kDistinctlyManySolutions,
  /// <summary>There are infinitely many, equally good solutions.</summary>
  kInfinitelyManySolutions,
  /// <summary>No solution exists.</summary>
  kNoSolution,
}
