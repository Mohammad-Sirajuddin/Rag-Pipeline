// Decompiled with JetBrains decompiler
// Type: Inventor.InteractionEventsEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying which events are active during Interaction.</summary>
[Guid("D6164B0C-35CF-41E5-AF48-4C1FAB5C13C1")]
public enum InteractionEventsEnum
{
  /// <summary>None of the Events are active.</summary>
  kNoInteraction = 0,
  /// <summary>Only the Select Events is active.</summary>
  kSelectInteraction = 1,
  /// <summary>Only the MouseEvents is active.</summary>
  kMouseInteraction = 2,
  /// <summary>Only the Keyboard Events is active.</summary>
  kKeyboardInteraction = 4,
  /// <summary>Both, the Select and Keyboard Events are active.</summary>
  kSelectAndKeyboardInteraction = 5,
  /// <summary>Both, the Mouse and Keyboard Events are active.</summary>
  kMouseAndKeyboardInteraction = 6,
}
