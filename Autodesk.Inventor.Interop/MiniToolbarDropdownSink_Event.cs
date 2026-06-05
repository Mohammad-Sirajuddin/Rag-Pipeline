// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarDropdownSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (MiniToolbarDropdownSink), typeof (MiniToolbarDropdownSink_EventProvider))]
[ComVisible(false)]
public interface MiniToolbarDropdownSink_Event
{
  event MiniToolbarDropdownSink_OnPreMenuDisplayEventHandler OnPreMenuDisplay;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPreMenuDisplay(
    [In] MiniToolbarDropdownSink_OnPreMenuDisplayEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPreMenuDisplay(
    [In] MiniToolbarDropdownSink_OnPreMenuDisplayEventHandler obj0);

  event MiniToolbarDropdownSink_OnSelectEventHandler OnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSelect([In] MiniToolbarDropdownSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSelect([In] MiniToolbarDropdownSink_OnSelectEventHandler obj0);

  event MiniToolbarDropdownSink_OnItemRemoveEventHandler OnItemRemove;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnItemRemove(
    [In] MiniToolbarDropdownSink_OnItemRemoveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnItemRemove(
    [In] MiniToolbarDropdownSink_OnItemRemoveEventHandler obj0);

  event MiniToolbarDropdownSink_OnItemHoverEndEventHandler OnItemHoverEnd;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnItemHoverEnd(
    [In] MiniToolbarDropdownSink_OnItemHoverEndEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnItemHoverEnd(
    [In] MiniToolbarDropdownSink_OnItemHoverEndEventHandler obj0);

  event MiniToolbarDropdownSink_OnItemHoverStartEventHandler OnItemHoverStart;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnItemHoverStart(
    [In] MiniToolbarDropdownSink_OnItemHoverStartEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnItemHoverStart(
    [In] MiniToolbarDropdownSink_OnItemHoverStartEventHandler obj0);
}
