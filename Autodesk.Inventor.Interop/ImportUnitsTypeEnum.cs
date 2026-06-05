// Decompiled with JetBrains decompiler
// Type: Inventor.ImportUnitsTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Specifies the import document units type.</summary>
[Guid("8E6C8F95-411A-45D7-B565-643E93E66731")]
public enum ImportUnitsTypeEnum
{
  /// <summary>Indicates document units will be the same as the source.</summary>
  kSourceUnitsType = 110081, // 0x0001AE01
  /// <summary>Indicates document units will be inches.</summary>
  kInchUnitsType = 110082, // 0x0001AE02
  /// <summary>Indicates document units will be feet.</summary>
  kFootUnitsType = 110083, // 0x0001AE03
  /// <summary>Indicates document units will be centimeters.</summary>
  kCentimeterUnitsType = 110084, // 0x0001AE04
  /// <summary>Indicates document units will be millimeters.</summary>
  kMillimeterUnitsType = 110085, // 0x0001AE05
  /// <summary>Indicates document units will be meters.</summary>
  kMeterUnitsType = 110086, // 0x0001AE06
  /// <summary>Indicates document units will be microns.</summary>
  kMicronUnitsType = 110087, // 0x0001AE07
}
