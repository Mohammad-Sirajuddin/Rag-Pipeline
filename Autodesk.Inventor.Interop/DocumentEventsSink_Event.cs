// Decompiled with JetBrains decompiler
// Type: Inventor.DocumentEventsSink_Event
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
[ComEventInterface(typeof (DocumentEventsSink), typeof (DocumentEventsSink_EventProvider))]
public interface DocumentEventsSink_Event
{
  event DocumentEventsSink_OnSaveEventHandler OnSave;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSave([In] DocumentEventsSink_OnSaveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSave([In] DocumentEventsSink_OnSaveEventHandler obj0);

  event DocumentEventsSink_OnCloseEventHandler OnClose;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnClose([In] DocumentEventsSink_OnCloseEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnClose([In] DocumentEventsSink_OnCloseEventHandler obj0);

  event DocumentEventsSink_OnActivateEventHandler OnActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivate([In] DocumentEventsSink_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivate([In] DocumentEventsSink_OnActivateEventHandler obj0);

  event DocumentEventsSink_OnDeactivateEventHandler OnDeactivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeactivate([In] DocumentEventsSink_OnDeactivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeactivate([In] DocumentEventsSink_OnDeactivateEventHandler obj0);

  event DocumentEventsSink_OnChangeSelectSetEventHandler OnChangeSelectSet;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnChangeSelectSet(
    [In] DocumentEventsSink_OnChangeSelectSetEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnChangeSelectSet(
    [In] DocumentEventsSink_OnChangeSelectSetEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnChange([In] DocumentEventsSink_OnChangeEventHandler obj0);

  event DocumentEventsSink_OnChangeEventHandler OnChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnChange([In] DocumentEventsSink_OnChangeEventHandler obj0);

  event DocumentEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDelete([In] DocumentEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDelete([In] DocumentEventsSink_OnDeleteEventHandler obj0);
}
