// Decompiled with JetBrains decompiler
// Type: Inventor.ConstraintInferencePriorityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the preferred constraint type for automatic placement of constraints.</summary>
[Guid("2E46AABC-5AF4-4CB3-86D9-316DC7275376")]
public enum ConstraintInferencePriorityEnum
{
  /// <summary>Parallel and perpendicular constraints.</summary>
  kParallelAndPerpendicular = 104961, // 0x00019A01
  /// <summary>Horizontal and vertical constraints.</summary>
  kHorizontalAndVertical = 104962, // 0x00019A02
}
