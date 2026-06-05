// Decompiled with JetBrains decompiler
// Type: Inventor.PropertiesFor_PrivateModelInformationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>_Private Model Information {BB586990-AF3E-11d3-95A9-00A0C9B6E37A}: Private Inventor-defined Property Set meant for internal use only.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden)]
[Guid("9C88D3A4-C3EB-11D3-B79E-0060B0F159EF")]
public enum PropertiesFor_PrivateModelInformationEnum
{
  /// <summary>Length Units: Long (VT_I4), Read Only, UI in Document Settings, Always present, Document's Length Units as UnitsTypeEnum.</summary>
  kLengthUnits_PrivateModelInformation = 8,
  /// <summary>Angle Units: Long (VT_I4), Read Only, UI in Document Settings, Always present, Document's Angle Units as UnitsTypeEnum.</summary>
  kAngleUnits_PrivateModelInformation = 9,
  /// <summary>Time Units: Long (VT_I4), Read Only, UI in Document Settings, Always present, Document's Time Units as UnitsTypeEnum.</summary>
  kTimeUnits_PrivateModelInformation = 10, // 0x0000000A
  /// <summary>Mass Units: Long (VT_I4), Read Only, UI in Document Settings, Always present, Document's Mass Units as UnitsTypeEnum.</summary>
  kMassUnits_PrivateModelInformation = 11, // 0x0000000B
  /// <summary>Length Display Precision: Long (VT_I4), Read Only,UI in Document Settings, Always present, Significant digits after decimal displayed for lengths.</summary>
  kLengthDisplayPrecision_PrivateModelInformation = 12, // 0x0000000C
  /// <summary>Angle Display Precision: Long (VT_I4), Read Only,UI in Document Settings, Always present, Significant digits after decimal displayed for angles.</summary>
  kAngleDisplayPrecision_PrivateModelInformation = 13, // 0x0000000D
  /// <summary>Compacted: Boolean (VT_BOOL), Read Only, No UI, Always present, Whether this file has been processed for compaction or not.</summary>
  kCompacted_PrivateModelInformation = 14, // 0x0000000E
  /// <summary>Available Pvs: String, Editable, No UI, Always present?? (default=FALSE), Lists the names of PVs available in assembly document.</summary>
  kAssemblyAvailablePvs_PrivateModelInformation = 15, // 0x0000000F
  /// <summary>Part Active Color Style: String, Read Only, No UI, Need not be present, XML string contains the active color style info of part document.</summary>
  kPartActiveColorStyle_PrivateModelInformation = 16, // 0x00000010
}
