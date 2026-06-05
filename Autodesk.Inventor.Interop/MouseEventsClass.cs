// Decompiled with JetBrains decompiler
// Type: Inventor.MouseEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("26EC46CE-6FFC-4605-8BB0-5C6198790433")]
[ClassInterface(ClassInterfaceType.None)]
[DefaultMember("Type")]
[ComSourceInterfaces("Inventor.MouseEventsSink\0\0")]
[ComImport]
public class MouseEventsClass : MouseEventsObject, MouseEvents, MouseEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern MouseEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern InteractionEvents Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50353665)]
  public virtual extern bool MouseMoveEnabled { [DispId(50353665), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50353665), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50353666)]
  public virtual extern bool PointInferenceEnabled { [DispId(50353666), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50353666), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50353667)]
  public virtual extern PointInferenceEnumerator PointInferences { [DispId(50353667), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMouseUp([In] MouseEventsSink_OnMouseUpEventHandler obj0);

  public virtual extern event MouseEventsSink_OnMouseUpEventHandler OnMouseUp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMouseUp([In] MouseEventsSink_OnMouseUpEventHandler obj0);

  public virtual extern event MouseEventsSink_OnMouseDownEventHandler OnMouseDown;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMouseDown([In] MouseEventsSink_OnMouseDownEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMouseDown([In] MouseEventsSink_OnMouseDownEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMouseClick([In] MouseEventsSink_OnMouseClickEventHandler obj0);

  public virtual extern event MouseEventsSink_OnMouseClickEventHandler OnMouseClick;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMouseClick([In] MouseEventsSink_OnMouseClickEventHandler obj0);

  public virtual extern event MouseEventsSink_OnMouseDoubleClickEventHandler OnMouseDoubleClick;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMouseDoubleClick(
    [In] MouseEventsSink_OnMouseDoubleClickEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMouseDoubleClick(
    [In] MouseEventsSink_OnMouseDoubleClickEventHandler obj0);

  public virtual extern event MouseEventsSink_OnMouseMoveEventHandler OnMouseMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMouseMove([In] MouseEventsSink_OnMouseMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMouseMove([In] MouseEventsSink_OnMouseMoveEventHandler obj0);

  public virtual extern event MouseEventsSink_OnMouseLeaveEventHandler OnMouseLeave;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMouseLeave([In] MouseEventsSink_OnMouseLeaveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMouseLeave([In] MouseEventsSink_OnMouseLeaveEventHandler obj0);
}
