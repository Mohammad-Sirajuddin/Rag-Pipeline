// Decompiled with JetBrains decompiler
// Type: Inventor.TriadEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (TriadEventsSink), typeof (TriadEventsSink_EventProvider))]
[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface TriadEventsSink_Event
{
  event TriadEventsSink_OnActivateEventHandler OnActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivate([In] TriadEventsSink_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivate([In] TriadEventsSink_OnActivateEventHandler obj0);

  event TriadEventsSink_OnEndMoveEventHandler OnEndMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEndMove([In] TriadEventsSink_OnEndMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEndMove([In] TriadEventsSink_OnEndMoveEventHandler obj0);

  event TriadEventsSink_OnMoveEventHandler OnMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMove([In] TriadEventsSink_OnMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMove([In] TriadEventsSink_OnMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEndSequence([In] TriadEventsSink_OnEndSequenceEventHandler obj0);

  event TriadEventsSink_OnEndSequenceEventHandler OnEndSequence;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEndSequence([In] TriadEventsSink_OnEndSequenceEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStartSequence([In] TriadEventsSink_OnStartSequenceEventHandler obj0);

  event TriadEventsSink_OnStartSequenceEventHandler OnStartSequence;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStartSequence([In] TriadEventsSink_OnStartSequenceEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMoveTriadOnlyToggle(
    [In] TriadEventsSink_OnMoveTriadOnlyToggleEventHandler obj0);

  event TriadEventsSink_OnMoveTriadOnlyToggleEventHandler OnMoveTriadOnlyToggle;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMoveTriadOnlyToggle(
    [In] TriadEventsSink_OnMoveTriadOnlyToggleEventHandler obj0);

  event TriadEventsSink_OnStartMoveEventHandler OnStartMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStartMove([In] TriadEventsSink_OnStartMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStartMove([In] TriadEventsSink_OnStartMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnTerminate([In] TriadEventsSink_OnTerminateEventHandler obj0);

  event TriadEventsSink_OnTerminateEventHandler OnTerminate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnTerminate([In] TriadEventsSink_OnTerminateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSegmentSelectionChange(
    [In] TriadEventsSink_OnSegmentSelectionChangeEventHandler obj0);

  event TriadEventsSink_OnSegmentSelectionChangeEventHandler OnSegmentSelectionChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSegmentSelectionChange(
    [In] TriadEventsSink_OnSegmentSelectionChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEndSequence2([In] TriadEventsSink_OnEndSequence2EventHandler obj0);

  event TriadEventsSink_OnEndSequence2EventHandler OnEndSequence2;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEndSequence2([In] TriadEventsSink_OnEndSequence2EventHandler obj0);

  event TriadEventsSink_OnTerminate2EventHandler OnTerminate2;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnTerminate2([In] TriadEventsSink_OnTerminate2EventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnTerminate2([In] TriadEventsSink_OnTerminate2EventHandler obj0);

  event TriadEventsSink_OnMoveTriadOnlyToggle2EventHandler OnMoveTriadOnlyToggle2;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMoveTriadOnlyToggle2(
    [In] TriadEventsSink_OnMoveTriadOnlyToggle2EventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMoveTriadOnlyToggle2(
    [In] TriadEventsSink_OnMoveTriadOnlyToggle2EventHandler obj0);
}
