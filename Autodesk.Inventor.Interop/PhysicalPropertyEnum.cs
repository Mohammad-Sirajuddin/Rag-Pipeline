// Decompiled with JetBrains decompiler
// Type: Inventor.PhysicalPropertyEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating physical properties associated with a model.</summary>
[Guid("5158B104-2303-410D-9CD5-E0268B138783")]
public enum PhysicalPropertyEnum
{
  /// <summary>Mass of the model.</summary>
  kPhysicalModelMass = 72449, // 0x00011B01
  /// <summary>Area of the model.</summary>
  kPhysicalModelArea = 72450, // 0x00011B02
  /// <summary>Volume of the model.</summary>
  kPhysicalModelVolume = 72451, // 0x00011B03
  /// <summary>Density of the model.</summary>
  kPhysicalModelDensity = 72452, // 0x00011B04
}
