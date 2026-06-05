// Decompiled with JetBrains decompiler
// Type: Inventor.ConstraintPriorityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the preferred constraint type for automatic placement of constraints.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden)]
[Guid("5B9AB9B2-518C-4D7F-917B-8AA0A78F25D1")]
public enum ConstraintPriorityEnum
{
  /// <summary>Parallel and perpendicular constraint.</summary>
  kParallelAndPerpendicularPriority = 50433, // 0x0000C501
  /// <summary>Horizontal and vertical constraint.</summary>
  kHorizontalAndVerticalPriority = 50434, // 0x0000C502
  /// <summary>None.</summary>
  kNonePriority = 50435, // 0x0000C503
}
