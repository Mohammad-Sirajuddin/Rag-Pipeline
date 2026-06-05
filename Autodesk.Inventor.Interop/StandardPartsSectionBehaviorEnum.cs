// Decompiled with JetBrains decompiler
// Type: Inventor.StandardPartsSectionBehaviorEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the sectioning behavior for standard parts when section views are created in the drawing.</summary>
[Guid("AC8F4711-BCF1-43BD-9080-C9CCCE9D3843")]
public enum StandardPartsSectionBehaviorEnum
{
  /// <summary>Standard parts should always be sectioned irrespective of the settings.</summary>
  kAlwaysSectionStandardParts = 66561, // 0x00010401
  /// <summary>Standard parts should never be sectioned irrespective of the settings.</summary>
  kNeverSectionStandardParts = 66562, // 0x00010402
  /// <summary>The drawing browser settings should be obeyed when sectioning standard parts.</summary>
  kObeyBrowserSettingsSectionStandardParts = 66563, // 0x00010403
}
