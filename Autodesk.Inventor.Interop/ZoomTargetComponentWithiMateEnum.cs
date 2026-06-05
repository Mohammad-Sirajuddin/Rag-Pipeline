// Decompiled with JetBrains decompiler
// Type: Inventor.ZoomTargetComponentWithiMateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants signifying the state of a link.</summary>
[Guid("3A8EE79A-7E62-43C7-96A4-10945AD8638B")]
public enum ZoomTargetComponentWithiMateEnum
{
  /// <summary>No zoom is performed.</summary>
  kZoomTargetNone = 55809, // 0x0000DA01
  /// <summary>Zooms in on the placed part so that it fills the graphics window.</summary>
  kZoomTargetPlacedComponent = 55810, // 0x0000DA02
  /// <summary>Zooms the assembly so that all elements in the model fit in the graphics window.</summary>
  kZoomTargetAll = 55811, // 0x0000DA03
}
