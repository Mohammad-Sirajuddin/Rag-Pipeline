// Decompiled with JetBrains decompiler
// Type: Inventor.BIMConnectorDefinitionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Shape of BIM Connector.</summary>
[Guid("C7C1E47A-9A87-4499-BCC1-13E498F9E4F1")]
public enum BIMConnectorDefinitionTypeEnum
{
  /// <summary>BIM Cable Tray Connector.</summary>
  kBIMCableTrayConnectorType = 92929, // 0x00016B01
  /// <summary>BIM Conduit Connector.</summary>
  kBIMConduitConnectorType = 92930, // 0x00016B02
  /// <summary>BIM Duct Connector.</summary>
  kBIMDuctConnectorType = 92931, // 0x00016B03
  /// <summary>BIM Electrical Connector.</summary>
  kBIMElectricalConnectorType = 92932, // 0x00016B04
  /// <summary>BIM Pipe Connector.</summary>
  kBIMPipeConnectorType = 92933, // 0x00016B05
}
