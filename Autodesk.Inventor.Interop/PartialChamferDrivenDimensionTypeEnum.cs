// Decompiled with JetBrains decompiler
// Type: Inventor.PartialChamferDrivenDimensionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the driven dimension type of a partial chamfer.</summary>
[Guid("38F7A839-8737-4B1A-9CB7-980913B237BB")]
public enum PartialChamferDrivenDimensionTypeEnum
{
  /// <summary>Start distance driven dimension.</summary>
  kChamferDistanceDirvenDimensionType = 115201, // 0x0001C201
  /// <summary>Chamfer distance driven dimension.</summary>
  kStartDistanceDirvenDimensionType = 115202, // 0x0001C202
  /// <summary>End distance driven dimension.</summary>
  kEndDistanceDirvenDimensionType = 115203, // 0x0001C203
}
