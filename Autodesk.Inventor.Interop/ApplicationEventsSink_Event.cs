// Decompiled with JetBrains decompiler
// Type: Inventor.ApplicationEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (ApplicationEventsSink), typeof (ApplicationEventsSink_EventProvider))]
[ComVisible(false)]
public interface ApplicationEventsSink_Event
{
  event ApplicationEventsSink_OnNewDocumentEventHandler OnNewDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewDocument(
    [In] ApplicationEventsSink_OnNewDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewDocument(
    [In] ApplicationEventsSink_OnNewDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnInitializeDocument(
    [In] ApplicationEventsSink_OnInitializeDocumentEventHandler obj0);

  event ApplicationEventsSink_OnInitializeDocumentEventHandler OnInitializeDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnInitializeDocument(
    [In] ApplicationEventsSink_OnInitializeDocumentEventHandler obj0);

  event ApplicationEventsSink_OnOpenDocumentEventHandler OnOpenDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnOpenDocument(
    [In] ApplicationEventsSink_OnOpenDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnOpenDocument(
    [In] ApplicationEventsSink_OnOpenDocumentEventHandler obj0);

  event ApplicationEventsSink_OnSaveDocumentEventHandler OnSaveDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSaveDocument(
    [In] ApplicationEventsSink_OnSaveDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSaveDocument(
    [In] ApplicationEventsSink_OnSaveDocumentEventHandler obj0);

  event ApplicationEventsSink_OnCloseDocumentEventHandler OnCloseDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCloseDocument(
    [In] ApplicationEventsSink_OnCloseDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCloseDocument(
    [In] ApplicationEventsSink_OnCloseDocumentEventHandler obj0);

  event ApplicationEventsSink_OnTerminateDocumentEventHandler OnTerminateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnTerminateDocument(
    [In] ApplicationEventsSink_OnTerminateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnTerminateDocument(
    [In] ApplicationEventsSink_OnTerminateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateDocument(
    [In] ApplicationEventsSink_OnActivateDocumentEventHandler obj0);

  event ApplicationEventsSink_OnActivateDocumentEventHandler OnActivateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateDocument(
    [In] ApplicationEventsSink_OnActivateDocumentEventHandler obj0);

  event ApplicationEventsSink_OnDeactivateDocumentEventHandler OnDeactivateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeactivateDocument(
    [In] ApplicationEventsSink_OnDeactivateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeactivateDocument(
    [In] ApplicationEventsSink_OnDeactivateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnUndoOpenDocument(
    [In] ApplicationEventsSink_OnUndoOpenDocumentEventHandler obj0);

  event ApplicationEventsSink_OnUndoOpenDocumentEventHandler OnUndoOpenDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnUndoOpenDocument(
    [In] ApplicationEventsSink_OnUndoOpenDocumentEventHandler obj0);

  event ApplicationEventsSink_OnNewViewEventHandler OnNewView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewView([In] ApplicationEventsSink_OnNewViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewView([In] ApplicationEventsSink_OnNewViewEventHandler obj0);

  event ApplicationEventsSink_OnDisplayModeChangeEventHandler OnDisplayModeChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDisplayModeChange(
    [In] ApplicationEventsSink_OnDisplayModeChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDisplayModeChange(
    [In] ApplicationEventsSink_OnDisplayModeChangeEventHandler obj0);

  event ApplicationEventsSink_OnCloseViewEventHandler OnCloseView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCloseView([In] ApplicationEventsSink_OnCloseViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCloseView([In] ApplicationEventsSink_OnCloseViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateView(
    [In] ApplicationEventsSink_OnActivateViewEventHandler obj0);

  event ApplicationEventsSink_OnActivateViewEventHandler OnActivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateView(
    [In] ApplicationEventsSink_OnActivateViewEventHandler obj0);

  event ApplicationEventsSink_OnDeactivateViewEventHandler OnDeactivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeactivateView(
    [In] ApplicationEventsSink_OnDeactivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeactivateView(
    [In] ApplicationEventsSink_OnDeactivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewWebView(
    [In] ApplicationEventsSink_OnNewWebViewEventHandler obj0);

  event ApplicationEventsSink_OnNewWebViewEventHandler OnNewWebView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewWebView(
    [In] ApplicationEventsSink_OnNewWebViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCloseWebView(
    [In] ApplicationEventsSink_OnCloseWebViewEventHandler obj0);

  event ApplicationEventsSink_OnCloseWebViewEventHandler OnCloseWebView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCloseWebView(
    [In] ApplicationEventsSink_OnCloseWebViewEventHandler obj0);

  event ApplicationEventsSink_OnActivateWebViewEventHandler OnActivateWebView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateWebView(
    [In] ApplicationEventsSink_OnActivateWebViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateWebView(
    [In] ApplicationEventsSink_OnActivateWebViewEventHandler obj0);

  event ApplicationEventsSink_OnDeactivateWebViewEventHandler OnDeactivateWebView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeactivateWebView(
    [In] ApplicationEventsSink_OnDeactivateWebViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeactivateWebView(
    [In] ApplicationEventsSink_OnDeactivateWebViewEventHandler obj0);

  event ApplicationEventsSink_OnWebViewActEventHandler OnWebViewAct;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnWebViewAct(
    [In] ApplicationEventsSink_OnWebViewActEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnWebViewAct(
    [In] ApplicationEventsSink_OnWebViewActEventHandler obj0);

  event ApplicationEventsSink_OnQuitEventHandler OnQuit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnQuit([In] ApplicationEventsSink_OnQuitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnQuit([In] ApplicationEventsSink_OnQuitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewEditObject(
    [In] ApplicationEventsSink_OnNewEditObjectEventHandler obj0);

  event ApplicationEventsSink_OnNewEditObjectEventHandler OnNewEditObject;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewEditObject(
    [In] ApplicationEventsSink_OnNewEditObjectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnTranslateDocument(
    [In] ApplicationEventsSink_OnTranslateDocumentEventHandler obj0);

  event ApplicationEventsSink_OnTranslateDocumentEventHandler OnTranslateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnTranslateDocument(
    [In] ApplicationEventsSink_OnTranslateDocumentEventHandler obj0);

  event ApplicationEventsSink_OnActiveProjectChangedEventHandler OnActiveProjectChanged;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActiveProjectChanged(
    [In] ApplicationEventsSink_OnActiveProjectChangedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActiveProjectChanged(
    [In] ApplicationEventsSink_OnActiveProjectChangedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnProjectDeleted(
    [In] ApplicationEventsSink_OnProjectDeletedEventHandler obj0);

  event ApplicationEventsSink_OnProjectDeletedEventHandler OnProjectDeleted;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnProjectDeleted(
    [In] ApplicationEventsSink_OnProjectDeletedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnProjectRenamed(
    [In] ApplicationEventsSink_OnProjectRenamedEventHandler obj0);

  event ApplicationEventsSink_OnProjectRenamedEventHandler OnProjectRenamed;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnProjectRenamed(
    [In] ApplicationEventsSink_OnProjectRenamedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnProjectAdded(
    [In] ApplicationEventsSink_OnProjectAddedEventHandler obj0);

  event ApplicationEventsSink_OnProjectAddedEventHandler OnProjectAdded;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnProjectAdded(
    [In] ApplicationEventsSink_OnProjectAddedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDocumentChange(
    [In] ApplicationEventsSink_OnDocumentChangeEventHandler obj0);

  event ApplicationEventsSink_OnDocumentChangeEventHandler OnDocumentChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDocumentChange(
    [In] ApplicationEventsSink_OnDocumentChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnReady([In] ApplicationEventsSink_OnReadyEventHandler obj0);

  event ApplicationEventsSink_OnReadyEventHandler OnReady;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnReady([In] ApplicationEventsSink_OnReadyEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMigrateDocument(
    [In] ApplicationEventsSink_OnMigrateDocumentEventHandler obj0);

  event ApplicationEventsSink_OnMigrateDocumentEventHandler OnMigrateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMigrateDocument(
    [In] ApplicationEventsSink_OnMigrateDocumentEventHandler obj0);

  event ApplicationEventsSink_OnRestart32BitHostEventHandler OnRestart32BitHost;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnRestart32BitHost(
    [In] ApplicationEventsSink_OnRestart32BitHostEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnRestart32BitHost(
    [In] ApplicationEventsSink_OnRestart32BitHostEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnApplicationOptionChange(
    [In] ApplicationEventsSink_OnApplicationOptionChangeEventHandler obj0);

  event ApplicationEventsSink_OnApplicationOptionChangeEventHandler OnApplicationOptionChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnApplicationOptionChange(
    [In] ApplicationEventsSink_OnApplicationOptionChangeEventHandler obj0);

  event ApplicationEventsSink_OnMoveApplicationWindowEventHandler OnMoveApplicationWindow;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMoveApplicationWindow(
    [In] ApplicationEventsSink_OnMoveApplicationWindowEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMoveApplicationWindow(
    [In] ApplicationEventsSink_OnMoveApplicationWindowEventHandler obj0);

  event ApplicationEventsSink_OnResizeApplicationWindowEventHandler OnResizeApplicationWindow;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnResizeApplicationWindow(
    [In] ApplicationEventsSink_OnResizeApplicationWindowEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnResizeApplicationWindow(
    [In] ApplicationEventsSink_OnResizeApplicationWindowEventHandler obj0);

  event ApplicationEventsSink_OnMoveViewEventHandler OnMoveView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMoveView([In] ApplicationEventsSink_OnMoveViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMoveView([In] ApplicationEventsSink_OnMoveViewEventHandler obj0);

  event ApplicationEventsSink_OnResizeViewEventHandler OnResizeView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnResizeView(
    [In] ApplicationEventsSink_OnResizeViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnResizeView(
    [In] ApplicationEventsSink_OnResizeViewEventHandler obj0);
}
