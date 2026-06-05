// Decompiled with JetBrains decompiler
// Type: Inventor.UpdatePropertiesOnSaveForFileTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating whether properties should be updated when part or assembly files are saved.</summary>
[Guid("4453756A-F2F2-4369-8E82-63D4265EE143")]
public enum UpdatePropertiesOnSaveForFileTypeEnum
{
  /// <summary>Neither part nor assembly files should be updated.</summary>
  kDontUpdateProperties = 71681, // 0x00011801
  /// <summary>Only properties of part files should be updated.</summary>
  kUpdatePropertiesForPartsOnly = 71682, // 0x00011802
  /// <summary>Both part and assembly files should be updated.</summary>
  kUpdatePropertiesForPartsAndAssemblies = 71683, // 0x00011803
}
