// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionAlignmentTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the various types of dimension alignment.</summary>
[Guid("F1283BFF-F9FD-47C3-B274-98F8F6BFF618")]
public enum DimensionAlignmentTypeEnum
{
  /// <summary>All alignments valid.</summary>
  kDefaultAlignmentType = 50177, // 0x0000C401
  /// <summary>Aligned alignment.</summary>
  kAlignedAlignmentType = 50178, // 0x0000C402
  /// <summary>Horizontal alignment.</summary>
  kHorizontalAlignmentType = 50179, // 0x0000C403
  /// <summary>Vertical alignment.</summary>
  kVerticalAlignmentType = 50180, // 0x0000C404
}
