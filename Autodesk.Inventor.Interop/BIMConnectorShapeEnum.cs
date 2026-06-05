// Decompiled with JetBrains decompiler
// Type: Inventor.BIMConnectorShapeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Shape of BIM Connector.</summary>
[Guid("F98A4C47-A653-4370-889D-B2761BCFE66F")]
public enum BIMConnectorShapeEnum
{
  /// <summary>Undefined BIM Connector Shape.</summary>
  kUndefinedShapeConnector = 92673, // 0x00016A01
  /// <summary>Rectangle BIM Connector Shape.</summary>
  kRectangularShapeConnector = 92674, // 0x00016A02
  /// <summary>Circle BIM Connector Shape.</summary>
  kCircularShapeConnector = 92675, // 0x00016A03
  /// <summary>Oval BIM Connector Shape.</summary>
  kOvalShapeConnector = 92676, // 0x00016A04
}
