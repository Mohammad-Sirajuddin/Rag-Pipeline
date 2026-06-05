// Decompiled with JetBrains decompiler
// Type: Inventor.IRxApplicationEvents_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[ComEventInterface(typeof (IRxApplicationEvents), typeof (IRxApplicationEvents_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface IRxApplicationEvents_Event
{
  event IRxApplicationEvents_OnNewDocumentEventHandler OnNewDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewDocument(
    [In] IRxApplicationEvents_OnNewDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewDocument(
    [In] IRxApplicationEvents_OnNewDocumentEventHandler obj0);

  event IRxApplicationEvents_OnOpenDocumentEventHandler OnOpenDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnOpenDocument(
    [In] IRxApplicationEvents_OnOpenDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnOpenDocument(
    [In] IRxApplicationEvents_OnOpenDocumentEventHandler obj0);

  event IRxApplicationEvents_OnSaveDocumentEventHandler OnSaveDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSaveDocument(
    [In] IRxApplicationEvents_OnSaveDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSaveDocument(
    [In] IRxApplicationEvents_OnSaveDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCloseDocument(
    [In] IRxApplicationEvents_OnCloseDocumentEventHandler obj0);

  event IRxApplicationEvents_OnCloseDocumentEventHandler OnCloseDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCloseDocument(
    [In] IRxApplicationEvents_OnCloseDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateDocument(
    [In] IRxApplicationEvents_OnActivateDocumentEventHandler obj0);

  event IRxApplicationEvents_OnActivateDocumentEventHandler OnActivateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateDocument(
    [In] IRxApplicationEvents_OnActivateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeactivateDocument(
    [In] IRxApplicationEvents_OnDeactivateDocumentEventHandler obj0);

  event IRxApplicationEvents_OnDeactivateDocumentEventHandler OnDeactivateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeactivateDocument(
    [In] IRxApplicationEvents_OnDeactivateDocumentEventHandler obj0);

  event IRxApplicationEvents_OnNewViewEventHandler OnNewView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewView([In] IRxApplicationEvents_OnNewViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewView([In] IRxApplicationEvents_OnNewViewEventHandler obj0);

  event IRxApplicationEvents_OnCloseViewEventHandler OnCloseView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCloseView([In] IRxApplicationEvents_OnCloseViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCloseView([In] IRxApplicationEvents_OnCloseViewEventHandler obj0);

  event IRxApplicationEvents_OnActivateViewEventHandler OnActivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateView(
    [In] IRxApplicationEvents_OnActivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateView(
    [In] IRxApplicationEvents_OnActivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeactivateView(
    [In] IRxApplicationEvents_OnDeactivateViewEventHandler obj0);

  event IRxApplicationEvents_OnDeactivateViewEventHandler OnDeactivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeactivateView(
    [In] IRxApplicationEvents_OnDeactivateViewEventHandler obj0);

  event IRxApplicationEvents_OnQuitEventHandler OnQuit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnQuit([In] IRxApplicationEvents_OnQuitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnQuit([In] IRxApplicationEvents_OnQuitEventHandler obj0);
}
