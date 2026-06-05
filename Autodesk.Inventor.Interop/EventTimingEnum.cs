// Decompiled with JetBrains decompiler
// Type: Inventor.EventTimingEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Codes specifying exactly when a particular Event was fired (Before/After).</summary>
[Guid("0B18EEF4-8293-11D2-B770-0060B0F159EF")]
public enum EventTimingEnum
{
  /// <summary>Event fired BEFORE native processing.</summary>
  kBefore = 4097, // 0x00001001
  /// <summary>Event fired AFTER native processing.</summary>
  kAfter = 4098, // 0x00001002
  /// <summary>Event fired if the native processing ABORTED.</summary>
  kAbort = 4099, // 0x00001003
}
