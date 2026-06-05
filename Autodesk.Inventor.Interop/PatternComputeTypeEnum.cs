// Decompiled with JetBrains decompiler
// Type: Inventor.PatternComputeTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the pattern compute type.</summary>
[Guid("EAF833D5-84D4-4035-B635-E2525638F343")]
public enum PatternComputeTypeEnum
{
  /// <summary>All occurrences are created identically.</summary>
  kIdenticalCompute = 47361, // 0x0000B901
  /// <summary>Creation of occurrences adjusted to model.</summary>
  kAdjustToModelCompute = 47362, // 0x0000B902
  /// <summary>Optimized creation.</summary>
  kOptimizedCompute = 47363, // 0x0000B903
}
