// Decompiled with JetBrains decompiler
// Type: Inventor.DebugInstrumentationSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (DebugInstrumentationSink), typeof (DebugInstrumentationSink_EventProvider))]
[ComVisible(false)]
public interface DebugInstrumentationSink_Event
{
  event DebugInstrumentationSink_ObjectCreatedEventHandler ObjectCreated;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_ObjectCreated(
    [In] DebugInstrumentationSink_ObjectCreatedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_ObjectCreated(
    [In] DebugInstrumentationSink_ObjectCreatedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_ObjectDestroyed(
    [In] DebugInstrumentationSink_ObjectDestroyedEventHandler obj0);

  event DebugInstrumentationSink_ObjectDestroyedEventHandler ObjectDestroyed;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_ObjectDestroyed(
    [In] DebugInstrumentationSink_ObjectDestroyedEventHandler obj0);

  event DebugInstrumentationSink_ObjectAddRefdEventHandler ObjectAddRefd;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_ObjectAddRefd(
    [In] DebugInstrumentationSink_ObjectAddRefdEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_ObjectAddRefd(
    [In] DebugInstrumentationSink_ObjectAddRefdEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_ObjectReleased(
    [In] DebugInstrumentationSink_ObjectReleasedEventHandler obj0);

  event DebugInstrumentationSink_ObjectReleasedEventHandler ObjectReleased;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_ObjectReleased(
    [In] DebugInstrumentationSink_ObjectReleasedEventHandler obj0);

  event DebugInstrumentationSink_ObjectQueryInterfacedEventHandler ObjectQueryInterfaced;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_ObjectQueryInterfaced(
    [In] DebugInstrumentationSink_ObjectQueryInterfacedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_ObjectQueryInterfaced(
    [In] DebugInstrumentationSink_ObjectQueryInterfacedEventHandler obj0);

  event DebugInstrumentationSink_OnMemberInvokeEventHandler OnMemberInvoke;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMemberInvoke(
    [In] DebugInstrumentationSink_OnMemberInvokeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMemberInvoke(
    [In] DebugInstrumentationSink_OnMemberInvokeEventHandler obj0);
}
