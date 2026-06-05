// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarTextBoxSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (MiniToolbarTextBoxSink), typeof (MiniToolbarTextBoxSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public interface MiniToolbarTextBoxSink_Event
{
  event MiniToolbarTextBoxSink_OnChangeEventHandler OnChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnChange([In] MiniToolbarTextBoxSink_OnChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnChange([In] MiniToolbarTextBoxSink_OnChangeEventHandler obj0);

  event MiniToolbarTextBoxSink_OnEnterEventHandler OnEnter;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEnter([In] MiniToolbarTextBoxSink_OnEnterEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEnter([In] MiniToolbarTextBoxSink_OnEnterEventHandler obj0);

  event MiniToolbarTextBoxSink_OnExitEventHandler OnExit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnExit([In] MiniToolbarTextBoxSink_OnExitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnExit([In] MiniToolbarTextBoxSink_OnExitEventHandler obj0);

  event MiniToolbarTextBoxSink_OnItemHoverEndEventHandler OnItemHoverEnd;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnItemHoverEnd(
    [In] MiniToolbarTextBoxSink_OnItemHoverEndEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnItemHoverEnd(
    [In] MiniToolbarTextBoxSink_OnItemHoverEndEventHandler obj0);

  event MiniToolbarTextBoxSink_OnItemHoverStartEventHandler OnItemHoverStart;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnItemHoverStart(
    [In] MiniToolbarTextBoxSink_OnItemHoverStartEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnItemHoverStart(
    [In] MiniToolbarTextBoxSink_OnItemHoverStartEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnItemRemove(
    [In] MiniToolbarTextBoxSink_OnItemRemoveEventHandler obj0);

  event MiniToolbarTextBoxSink_OnItemRemoveEventHandler OnItemRemove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnItemRemove(
    [In] MiniToolbarTextBoxSink_OnItemRemoveEventHandler obj0);

  event MiniToolbarTextBoxSink_OnSelectEventHandler OnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSelect([In] MiniToolbarTextBoxSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSelect([In] MiniToolbarTextBoxSink_OnSelectEventHandler obj0);
}
