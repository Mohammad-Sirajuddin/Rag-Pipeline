// Decompiled with JetBrains decompiler
// Type: Inventor.TriadEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.TriadEventsSink\0\0")]
[ClassInterface(ClassInterfaceType.None)]
[DefaultMember("Type")]
[Guid("68BC4B61-96FC-4D5D-B4B5-10AEAC7EC05A")]
[ComImport]
public class TriadEventsClass : TriadEventsObject, TriadEvents, TriadEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern TriadEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern InteractionEvents Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50392065)]
  public virtual extern TriadSegmentEnum DegreesOfFreedom { [DispId(50392065), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50392065), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50392070)]
  public virtual extern Matrix GlobalTransform { [DispId(50392070), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50392070), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(50392066)]
  public virtual extern bool MoveTriadOnly { [DispId(50392066), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50392066), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50392067)]
  public virtual extern bool MoveTriadOnlyEnabled { [DispId(50392067), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50392067), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50392068)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void Reposition([In] TriadSegmentEnum TriadSegment, [MarshalAs(UnmanagedType.IDispatch), In] object AlignWith);

  [DispId(50392069)]
  public virtual extern bool Enabled { [DispId(50392069), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50392069), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50392071)]
  public virtual extern bool Repeat { [DispId(50392071), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50392071), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50392072)]
  public virtual extern bool IsInRedefineMode { [DispId(50392072), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  public virtual extern event TriadEventsSink_OnActivateEventHandler OnActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivate([In] TriadEventsSink_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivate([In] TriadEventsSink_OnActivateEventHandler obj0);

  public virtual extern event TriadEventsSink_OnEndMoveEventHandler OnEndMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnEndMove([In] TriadEventsSink_OnEndMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnEndMove([In] TriadEventsSink_OnEndMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMove([In] TriadEventsSink_OnMoveEventHandler obj0);

  public virtual extern event TriadEventsSink_OnMoveEventHandler OnMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMove([In] TriadEventsSink_OnMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnEndSequence([In] TriadEventsSink_OnEndSequenceEventHandler obj0);

  public virtual extern event TriadEventsSink_OnEndSequenceEventHandler OnEndSequence;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnEndSequence([In] TriadEventsSink_OnEndSequenceEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStartSequence([In] TriadEventsSink_OnStartSequenceEventHandler obj0);

  public virtual extern event TriadEventsSink_OnStartSequenceEventHandler OnStartSequence;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStartSequence([In] TriadEventsSink_OnStartSequenceEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMoveTriadOnlyToggle(
    [In] TriadEventsSink_OnMoveTriadOnlyToggleEventHandler obj0);

  public virtual extern event TriadEventsSink_OnMoveTriadOnlyToggleEventHandler OnMoveTriadOnlyToggle;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMoveTriadOnlyToggle(
    [In] TriadEventsSink_OnMoveTriadOnlyToggleEventHandler obj0);

  public virtual extern event TriadEventsSink_OnStartMoveEventHandler OnStartMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStartMove([In] TriadEventsSink_OnStartMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStartMove([In] TriadEventsSink_OnStartMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnTerminate([In] TriadEventsSink_OnTerminateEventHandler obj0);

  public virtual extern event TriadEventsSink_OnTerminateEventHandler OnTerminate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnTerminate([In] TriadEventsSink_OnTerminateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnSegmentSelectionChange(
    [In] TriadEventsSink_OnSegmentSelectionChangeEventHandler obj0);

  public virtual extern event TriadEventsSink_OnSegmentSelectionChangeEventHandler OnSegmentSelectionChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnSegmentSelectionChange(
    [In] TriadEventsSink_OnSegmentSelectionChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnEndSequence2([In] TriadEventsSink_OnEndSequence2EventHandler obj0);

  public virtual extern event TriadEventsSink_OnEndSequence2EventHandler OnEndSequence2;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnEndSequence2([In] TriadEventsSink_OnEndSequence2EventHandler obj0);

  public virtual extern event TriadEventsSink_OnTerminate2EventHandler OnTerminate2;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnTerminate2([In] TriadEventsSink_OnTerminate2EventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnTerminate2([In] TriadEventsSink_OnTerminate2EventHandler obj0);

  public virtual extern event TriadEventsSink_OnMoveTriadOnlyToggle2EventHandler OnMoveTriadOnlyToggle2;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMoveTriadOnlyToggle2(
    [In] TriadEventsSink_OnMoveTriadOnlyToggle2EventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMoveTriadOnlyToggle2(
    [In] TriadEventsSink_OnMoveTriadOnlyToggle2EventHandler obj0);
}
