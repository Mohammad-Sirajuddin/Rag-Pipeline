// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarComboBoxSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (MiniToolbarComboBoxSink), typeof (MiniToolbarComboBoxSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public interface MiniToolbarComboBoxSink_Event
{
  event MiniToolbarComboBoxSink_OnPreMenuDisplayEventHandler OnPreMenuDisplay;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPreMenuDisplay(
    [In] MiniToolbarComboBoxSink_OnPreMenuDisplayEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPreMenuDisplay(
    [In] MiniToolbarComboBoxSink_OnPreMenuDisplayEventHandler obj0);

  event MiniToolbarComboBoxSink_OnItemHoverEndEventHandler OnItemHoverEnd;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnItemHoverEnd(
    [In] MiniToolbarComboBoxSink_OnItemHoverEndEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnItemHoverEnd(
    [In] MiniToolbarComboBoxSink_OnItemHoverEndEventHandler obj0);

  event MiniToolbarComboBoxSink_OnItemHoverStartEventHandler OnItemHoverStart;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnItemHoverStart(
    [In] MiniToolbarComboBoxSink_OnItemHoverStartEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnItemHoverStart(
    [In] MiniToolbarComboBoxSink_OnItemHoverStartEventHandler obj0);

  event MiniToolbarComboBoxSink_OnItemRemoveEventHandler OnItemRemove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnItemRemove(
    [In] MiniToolbarComboBoxSink_OnItemRemoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnItemRemove(
    [In] MiniToolbarComboBoxSink_OnItemRemoveEventHandler obj0);

  event MiniToolbarComboBoxSink_OnSelectEventHandler OnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSelect([In] MiniToolbarComboBoxSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSelect([In] MiniToolbarComboBoxSink_OnSelectEventHandler obj0);
}
