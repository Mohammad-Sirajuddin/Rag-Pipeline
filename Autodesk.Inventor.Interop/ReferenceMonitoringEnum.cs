// Decompiled with JetBrains decompiler
// Type: Inventor.ReferenceMonitoringEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum for ReferenceMonitoring.</summary>
[Guid("79953D8A-6F52-46A3-9D93-CCA3C127812D")]
public enum ReferenceMonitoringEnum
{
  /// <summary>Inventor will not monitor changes to the file.</summary>
  kNoMonitor = 90625, // 0x00016201
  /// <summary>Inventor will monitor changes to the file and enable the Update button in the Inventor document if the file changes.</summary>
  kMonitorAndEnableUpdate = 90626, // 0x00016202
}
