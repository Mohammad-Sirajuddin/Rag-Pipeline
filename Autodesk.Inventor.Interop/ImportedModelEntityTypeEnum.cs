// Decompiled with JetBrains decompiler
// Type: Inventor.ImportedModelEntityTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Specifies the model entity type.</summary>
[Guid("0AB53163-CAA9-4881-B7A9-3378CDBD3E1A")]
public enum ImportedModelEntityTypeEnum
{
  /// <summary>Alias Entity.</summary>
  kAliasEntityType = 109825, // 0x0001AD01
  /// <summary>Alias Layer Entity.</summary>
  kAliasLayerEntityType = 109826, // 0x0001AD02
  /// <summary>Alias Surface Entity.</summary>
  kAliasSurfaceEntityType = 109827, // 0x0001AD03
  /// <summary>Assembly Entity.</summary>
  kAssemblyEntityType = 109828, // 0x0001AD04
  /// <summary>Part Entity.</summary>
  kPartEntityType = 109829, // 0x0001AD05
  /// <summary>Solid Entity.</summary>
  kSolidEntityType = 109830, // 0x0001AD06
  /// <summary>Surface Entity.</summary>
  kSurfaceEntityType = 109831, // 0x0001AD07
}
