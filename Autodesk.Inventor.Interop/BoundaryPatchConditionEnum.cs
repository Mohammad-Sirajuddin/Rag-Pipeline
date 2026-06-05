// Decompiled with JetBrains decompiler
// Type: Inventor.BoundaryPatchConditionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that specifies the type of boundary condition to apply.</summary>
[Guid("2CB7BB01-9A5E-4785-9077-F613B051067D")]
public enum BoundaryPatchConditionEnum
{
  /// <summary>The type of boundary condition is FreeBoundaryPatch.</summary>
  kFreeBoundaryPatchCondition = 63489, // 0x0000F801
  /// <summary>The type of boundary condition is TangentBoundaryPatch.</summary>
  kTangentBoundaryPatchCondition = 63490, // 0x0000F802
  /// <summary>The type of boundary condition is ContinuousBoundaryPatch.</summary>
  kContinuousBoundaryPatchCondition = 63491, // 0x0000F803
}
