// Decompiled with JetBrains decompiler
// Type: Inventor.GeometryMoveableStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum for the different geometry moveable status types.</summary>
[Guid("AEB83B2C-CAEE-4793-B140-E322CC7557B8")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum GeometryMoveableStatusEnum
{
  /// <summary>The geometry is free to move.</summary>
  kFreeToMoveGeometryMoveableStatus = 53505, // 0x0000D101
  /// <summary>Other geometry will move along with this geometry, unless a dimension is relaxed.</summary>
  kMoveableByDimensionChangeGeometryMoveableStatus = 53506, // 0x0000D102
  /// <summary>The geometry is fixed.</summary>
  kFixedGeometryMoveableStatus = 53507, // 0x0000D103
  /// <summary>The moveable status of the geometry is unknown.</summary>
  kUnknownGeometryMoveableStatus = 53508, // 0x0000D104
}
