// Decompiled with JetBrains decompiler
// Type: Inventor.SelectEventsSink_Event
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
[ComEventInterface(typeof (SelectEventsSink), typeof (SelectEventsSink_EventProvider))]
public interface SelectEventsSink_Event
{
  event SelectEventsSink_OnPreSelectEventHandler OnPreSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPreSelect([In] SelectEventsSink_OnPreSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPreSelect([In] SelectEventsSink_OnPreSelectEventHandler obj0);

  event SelectEventsSink_OnPreSelectMouseMoveEventHandler OnPreSelectMouseMove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPreSelectMouseMove(
    [In] SelectEventsSink_OnPreSelectMouseMoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPreSelectMouseMove(
    [In] SelectEventsSink_OnPreSelectMouseMoveEventHandler obj0);

  event SelectEventsSink_OnStopPreSelectEventHandler OnStopPreSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStopPreSelect([In] SelectEventsSink_OnStopPreSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStopPreSelect([In] SelectEventsSink_OnStopPreSelectEventHandler obj0);

  event SelectEventsSink_OnSelectEventHandler OnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSelect([In] SelectEventsSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSelect([In] SelectEventsSink_OnSelectEventHandler obj0);

  event SelectEventsSink_OnUnSelectEventHandler OnUnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnUnSelect([In] SelectEventsSink_OnUnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnUnSelect([In] SelectEventsSink_OnUnSelectEventHandler obj0);
}
