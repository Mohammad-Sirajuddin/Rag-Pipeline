// Decompiled with JetBrains decompiler
// Type: Inventor.DWFPublishModeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the DWF publishing mode.</summary>
[Guid("0909DDDF-BE75-4934-A93C-CF60FE1189B8")]
public enum DWFPublishModeEnum
{
  /// <summary>Only the current view and the state of the document will be published to the DWF file.</summary>
  kBasicDWFPublish = 62721, // 0x0000F501
  /// <summary>The full context of the current document will be published to the DWF file.</summary>
  kCompleteDWFPublish = 62722, // 0x0000F502
  /// <summary>Only the selected data will be published to the DWF file.</summary>
  kCustomDWFPublish = 62723, // 0x0000F503
}
