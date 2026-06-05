// Decompiled with JetBrains decompiler
// Type: Inventor.ReportLocationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the save location for a translation report.</summary>
[Guid("0A1A2C19-FF10-4FEB-BEA5-0B27DCDB7B54")]
public enum ReportLocationEnum
{
  /// <summary>No translation report generated.</summary>
  kNoReport = 107777, // 0x0001A501
  /// <summary>Translation report saved inside the document.</summary>
  kEmbeddedReport = 107778, // 0x0001A502
  /// <summary>Translation report saved to an external file.</summary>
  kExternalReport = 107779, // 0x0001A503
}
