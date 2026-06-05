// Decompiled with JetBrains decompiler
// Type: Inventor.SelectType
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

#nullable disable
namespace Inventor;

/// <summary>DMAC list of bit-fields that are used to specify the selection region relative to a shape.</summary>
public enum SelectType
{
  /// <summary>Select the elements inside the polygon.</summary>
  SELECTTYPE_INSIDE = 1,
  /// <summary>Select elements overlapping either INSIDE or OUTSIDE.</summary>
  SELECTTYPE_OVERLAP = 2,
}
