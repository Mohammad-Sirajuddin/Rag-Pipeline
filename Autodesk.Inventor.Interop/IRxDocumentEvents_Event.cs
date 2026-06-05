// Decompiled with JetBrains decompiler
// Type: Inventor.IRxDocumentEvents_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (IRxDocumentEvents), typeof (IRxDocumentEvents_EventProvider))]
[ComVisible(false)]
public interface IRxDocumentEvents_Event
{
  event IRxDocumentEvents_OnSaveEventHandler OnSave;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSave([In] IRxDocumentEvents_OnSaveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSave([In] IRxDocumentEvents_OnSaveEventHandler obj0);

  event IRxDocumentEvents_OnCloseEventHandler OnClose;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnClose([In] IRxDocumentEvents_OnCloseEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnClose([In] IRxDocumentEvents_OnCloseEventHandler obj0);

  event IRxDocumentEvents_OnActivateEventHandler OnActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivate([In] IRxDocumentEvents_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivate([In] IRxDocumentEvents_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeactivate([In] IRxDocumentEvents_OnDeactivateEventHandler obj0);

  event IRxDocumentEvents_OnDeactivateEventHandler OnDeactivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeactivate([In] IRxDocumentEvents_OnDeactivateEventHandler obj0);

  event IRxDocumentEvents_OnNewViewEventHandler OnNewView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewView([In] IRxDocumentEvents_OnNewViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewView([In] IRxDocumentEvents_OnNewViewEventHandler obj0);

  event IRxDocumentEvents_OnCloseViewEventHandler OnCloseView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCloseView([In] IRxDocumentEvents_OnCloseViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCloseView([In] IRxDocumentEvents_OnCloseViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateView([In] IRxDocumentEvents_OnActivateViewEventHandler obj0);

  event IRxDocumentEvents_OnActivateViewEventHandler OnActivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateView([In] IRxDocumentEvents_OnActivateViewEventHandler obj0);

  event IRxDocumentEvents_OnDeactivateViewEventHandler OnDeactivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeactivateView(
    [In] IRxDocumentEvents_OnDeactivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeactivateView(
    [In] IRxDocumentEvents_OnDeactivateViewEventHandler obj0);
}
