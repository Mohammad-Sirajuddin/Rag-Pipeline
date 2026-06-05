// Decompiled with JetBrains decompiler
// Type: Inventor._DocPerformanceMonitorSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (_DocPerformanceMonitorSink), typeof (_DocPerformanceMonitorSink_EventProvider))]
public interface _DocPerformanceMonitorSink_Event
{
  event _DocPerformanceMonitorSink_OnSegmentLoadEventHandler OnSegmentLoad;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSegmentLoad(
    [In] _DocPerformanceMonitorSink_OnSegmentLoadEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSegmentLoad(
    [In] _DocPerformanceMonitorSink_OnSegmentLoadEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDatabaseClose(
    [In] _DocPerformanceMonitorSink_OnDatabaseCloseEventHandler obj0);

  event _DocPerformanceMonitorSink_OnDatabaseCloseEventHandler OnDatabaseClose;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDatabaseClose(
    [In] _DocPerformanceMonitorSink_OnDatabaseCloseEventHandler obj0);

  event _DocPerformanceMonitorSink_OnIStorageOpenEventHandler OnIStorageOpen;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnIStorageOpen(
    [In] _DocPerformanceMonitorSink_OnIStorageOpenEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnIStorageOpen(
    [In] _DocPerformanceMonitorSink_OnIStorageOpenEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnIStorageClose(
    [In] _DocPerformanceMonitorSink_OnIStorageCloseEventHandler obj0);

  event _DocPerformanceMonitorSink_OnIStorageCloseEventHandler OnIStorageClose;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnIStorageClose(
    [In] _DocPerformanceMonitorSink_OnIStorageCloseEventHandler obj0);

  event _DocPerformanceMonitorSink_OnViewUpdateEventHandler OnViewUpdate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnViewUpdate(
    [In] _DocPerformanceMonitorSink_OnViewUpdateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnViewUpdate(
    [In] _DocPerformanceMonitorSink_OnViewUpdateEventHandler obj0);

  event _DocPerformanceMonitorSink_OnIdleEventHandler OnIdle;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnIdle([In] _DocPerformanceMonitorSink_OnIdleEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnIdle([In] _DocPerformanceMonitorSink_OnIdleEventHandler obj0);
}
