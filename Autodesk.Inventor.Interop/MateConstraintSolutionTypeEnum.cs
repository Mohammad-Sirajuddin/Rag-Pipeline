// Decompiled with JetBrains decompiler
// Type: Inventor.MateConstraintSolutionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum used to define the types of solution for a mate constraint.</summary>
[Guid("558AD0A5-3997-43C0-BC18-4DB75F639D6F")]
public enum MateConstraintSolutionTypeEnum
{
  /// <summary>Opposed solution type.</summary>
  kOpposedSolutionType = 115457, // 0x0001C301
  /// <summary>Aligned solution type.</summary>
  kAlignedSolutionType = 115458, // 0x0001C302
  /// <summary>Undirected solution type.</summary>
  kUndirectedSolutionType = 115459, // 0x0001C303
  /// <summary>No solution type.</summary>
  kNoSolutionType = 115460, // 0x0001C304
}
