// Decompiled with JetBrains decompiler
// Type: Inventor.iLogicEventTriggersFilterEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The enum describes the iLogic event triggers filter.</summary>
[Guid("C994AE9E-5118-4090-888E-B0CB91BF4C8B")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum iLogicEventTriggersFilterEnum
{
  /// <summary>All Events Enabled.</summary>
  kAllEventsEnabled = 119809, // 0x0001D401
  /// <summary>All Events Enabled Except AfterOpen And Close.</summary>
  kAllEventsEnabledExceptAfterOpenAndClose = 119810, // 0x0001D402
  /// <summary>No Events Enabled.</summary>
  kNoEventsEnabled = 119811, // 0x0001D403
}
