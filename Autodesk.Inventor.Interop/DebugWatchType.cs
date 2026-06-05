// Decompiled with JetBrains decompiler
// Type: Inventor.DebugWatchType
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying which object event types to watch.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden)]
[Guid("F6F33555-6984-11D5-8DF3-0010B541CAA8")]
public enum DebugWatchType
{
  /// <summary>No events are monitored.</summary>
  kNoneWatchType = 0,
  /// <summary>AddRef events are monitored.</summary>
  kAddRefWatchType = 1,
  /// <summary>Release events are monitored.</summary>
  kReleaseWatchType = 2,
  /// <summary>QueryInterface events are monitored.</summary>
  kQueryInterfaceWatchType = 4,
}
