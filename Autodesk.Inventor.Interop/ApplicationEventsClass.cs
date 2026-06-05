// Decompiled with JetBrains decompiler
// Type: Inventor.ApplicationEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.ApplicationEventsSink\0Inventor.IRxApplicationEvents\0\0")]
[DefaultMember("Type")]
[ClassInterface(ClassInterfaceType.None)]
[Guid("70109AAD-63C1-11D2-B78B-0060B0EC020B")]
[ComImport]
public class ApplicationEventsClass : 
  ApplicationEventsObject,
  ApplicationEvents,
  ApplicationEventsSink_Event,
  IRxApplicationEvents_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern ApplicationEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event ApplicationEventsSink_OnNewDocumentEventHandler OnNewDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewDocument(
    [In] ApplicationEventsSink_OnNewDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewDocument(
    [In] ApplicationEventsSink_OnNewDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnInitializeDocumentEventHandler OnInitializeDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnInitializeDocument(
    [In] ApplicationEventsSink_OnInitializeDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnInitializeDocument(
    [In] ApplicationEventsSink_OnInitializeDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnOpenDocument(
    [In] ApplicationEventsSink_OnOpenDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnOpenDocumentEventHandler OnOpenDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnOpenDocument(
    [In] ApplicationEventsSink_OnOpenDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnSaveDocumentEventHandler OnSaveDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnSaveDocument(
    [In] ApplicationEventsSink_OnSaveDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnSaveDocument(
    [In] ApplicationEventsSink_OnSaveDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnCloseDocumentEventHandler OnCloseDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnCloseDocument(
    [In] ApplicationEventsSink_OnCloseDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnCloseDocument(
    [In] ApplicationEventsSink_OnCloseDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnTerminateDocumentEventHandler OnTerminateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnTerminateDocument(
    [In] ApplicationEventsSink_OnTerminateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnTerminateDocument(
    [In] ApplicationEventsSink_OnTerminateDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnActivateDocumentEventHandler OnActivateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateDocument(
    [In] ApplicationEventsSink_OnActivateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateDocument(
    [In] ApplicationEventsSink_OnActivateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDeactivateDocument(
    [In] ApplicationEventsSink_OnDeactivateDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnDeactivateDocumentEventHandler OnDeactivateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDeactivateDocument(
    [In] ApplicationEventsSink_OnDeactivateDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnUndoOpenDocumentEventHandler OnUndoOpenDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnUndoOpenDocument(
    [In] ApplicationEventsSink_OnUndoOpenDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnUndoOpenDocument(
    [In] ApplicationEventsSink_OnUndoOpenDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewView([In] ApplicationEventsSink_OnNewViewEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnNewViewEventHandler OnNewView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewView([In] ApplicationEventsSink_OnNewViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDisplayModeChange(
    [In] ApplicationEventsSink_OnDisplayModeChangeEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnDisplayModeChangeEventHandler OnDisplayModeChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDisplayModeChange(
    [In] ApplicationEventsSink_OnDisplayModeChangeEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnCloseViewEventHandler OnCloseView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnCloseView([In] ApplicationEventsSink_OnCloseViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnCloseView([In] ApplicationEventsSink_OnCloseViewEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnActivateViewEventHandler OnActivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateView(
    [In] ApplicationEventsSink_OnActivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateView(
    [In] ApplicationEventsSink_OnActivateViewEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnDeactivateViewEventHandler OnDeactivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDeactivateView(
    [In] ApplicationEventsSink_OnDeactivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDeactivateView(
    [In] ApplicationEventsSink_OnDeactivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewWebView(
    [In] ApplicationEventsSink_OnNewWebViewEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnNewWebViewEventHandler OnNewWebView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewWebView(
    [In] ApplicationEventsSink_OnNewWebViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnCloseWebView(
    [In] ApplicationEventsSink_OnCloseWebViewEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnCloseWebViewEventHandler OnCloseWebView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnCloseWebView(
    [In] ApplicationEventsSink_OnCloseWebViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateWebView(
    [In] ApplicationEventsSink_OnActivateWebViewEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnActivateWebViewEventHandler OnActivateWebView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateWebView(
    [In] ApplicationEventsSink_OnActivateWebViewEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnDeactivateWebViewEventHandler OnDeactivateWebView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDeactivateWebView(
    [In] ApplicationEventsSink_OnDeactivateWebViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDeactivateWebView(
    [In] ApplicationEventsSink_OnDeactivateWebViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnWebViewAct(
    [In] ApplicationEventsSink_OnWebViewActEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnWebViewActEventHandler OnWebViewAct;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnWebViewAct(
    [In] ApplicationEventsSink_OnWebViewActEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnQuit([In] ApplicationEventsSink_OnQuitEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnQuitEventHandler OnQuit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnQuit([In] ApplicationEventsSink_OnQuitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewEditObject(
    [In] ApplicationEventsSink_OnNewEditObjectEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnNewEditObjectEventHandler OnNewEditObject;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewEditObject(
    [In] ApplicationEventsSink_OnNewEditObjectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnTranslateDocument(
    [In] ApplicationEventsSink_OnTranslateDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnTranslateDocumentEventHandler OnTranslateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnTranslateDocument(
    [In] ApplicationEventsSink_OnTranslateDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnActiveProjectChangedEventHandler OnActiveProjectChanged;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActiveProjectChanged(
    [In] ApplicationEventsSink_OnActiveProjectChangedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActiveProjectChanged(
    [In] ApplicationEventsSink_OnActiveProjectChangedEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnProjectDeletedEventHandler OnProjectDeleted;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnProjectDeleted(
    [In] ApplicationEventsSink_OnProjectDeletedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnProjectDeleted(
    [In] ApplicationEventsSink_OnProjectDeletedEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnProjectRenamedEventHandler OnProjectRenamed;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnProjectRenamed(
    [In] ApplicationEventsSink_OnProjectRenamedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnProjectRenamed(
    [In] ApplicationEventsSink_OnProjectRenamedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnProjectAdded(
    [In] ApplicationEventsSink_OnProjectAddedEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnProjectAddedEventHandler OnProjectAdded;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnProjectAdded(
    [In] ApplicationEventsSink_OnProjectAddedEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnDocumentChangeEventHandler OnDocumentChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDocumentChange(
    [In] ApplicationEventsSink_OnDocumentChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDocumentChange(
    [In] ApplicationEventsSink_OnDocumentChangeEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnReadyEventHandler OnReady;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnReady([In] ApplicationEventsSink_OnReadyEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnReady([In] ApplicationEventsSink_OnReadyEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnMigrateDocumentEventHandler OnMigrateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMigrateDocument(
    [In] ApplicationEventsSink_OnMigrateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMigrateDocument(
    [In] ApplicationEventsSink_OnMigrateDocumentEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnRestart32BitHostEventHandler OnRestart32BitHost;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnRestart32BitHost(
    [In] ApplicationEventsSink_OnRestart32BitHostEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnRestart32BitHost(
    [In] ApplicationEventsSink_OnRestart32BitHostEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnApplicationOptionChangeEventHandler OnApplicationOptionChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnApplicationOptionChange(
    [In] ApplicationEventsSink_OnApplicationOptionChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnApplicationOptionChange(
    [In] ApplicationEventsSink_OnApplicationOptionChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMoveApplicationWindow(
    [In] ApplicationEventsSink_OnMoveApplicationWindowEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnMoveApplicationWindowEventHandler OnMoveApplicationWindow;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMoveApplicationWindow(
    [In] ApplicationEventsSink_OnMoveApplicationWindowEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnResizeApplicationWindow(
    [In] ApplicationEventsSink_OnResizeApplicationWindowEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnResizeApplicationWindowEventHandler OnResizeApplicationWindow;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnResizeApplicationWindow(
    [In] ApplicationEventsSink_OnResizeApplicationWindowEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMoveView([In] ApplicationEventsSink_OnMoveViewEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnMoveViewEventHandler OnMoveView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMoveView([In] ApplicationEventsSink_OnMoveViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnResizeView(
    [In] ApplicationEventsSink_OnResizeViewEventHandler obj0);

  public virtual extern event ApplicationEventsSink_OnResizeViewEventHandler OnResizeView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnResizeView(
    [In] ApplicationEventsSink_OnResizeViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnNewDocument(
    [In] IRxApplicationEvents_OnNewDocumentEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnNewDocumentEventHandler IRxApplicationEvents_Event_OnNewDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnNewDocument(
    [In] IRxApplicationEvents_OnNewDocumentEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnOpenDocumentEventHandler IRxApplicationEvents_Event_OnOpenDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnOpenDocument(
    [In] IRxApplicationEvents_OnOpenDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnOpenDocument(
    [In] IRxApplicationEvents_OnOpenDocumentEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnSaveDocumentEventHandler IRxApplicationEvents_Event_OnSaveDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnSaveDocument(
    [In] IRxApplicationEvents_OnSaveDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnSaveDocument(
    [In] IRxApplicationEvents_OnSaveDocumentEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnCloseDocumentEventHandler IRxApplicationEvents_Event_OnCloseDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnCloseDocument(
    [In] IRxApplicationEvents_OnCloseDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnCloseDocument(
    [In] IRxApplicationEvents_OnCloseDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnActivateDocument(
    [In] IRxApplicationEvents_OnActivateDocumentEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnActivateDocumentEventHandler IRxApplicationEvents_Event_OnActivateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnActivateDocument(
    [In] IRxApplicationEvents_OnActivateDocumentEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnDeactivateDocumentEventHandler IRxApplicationEvents_Event_OnDeactivateDocument;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnDeactivateDocument(
    [In] IRxApplicationEvents_OnDeactivateDocumentEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnDeactivateDocument(
    [In] IRxApplicationEvents_OnDeactivateDocumentEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnNewViewEventHandler IRxApplicationEvents_Event_OnNewView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnNewView(
    [In] IRxApplicationEvents_OnNewViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnNewView(
    [In] IRxApplicationEvents_OnNewViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnCloseView(
    [In] IRxApplicationEvents_OnCloseViewEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnCloseViewEventHandler IRxApplicationEvents_Event_OnCloseView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnCloseView(
    [In] IRxApplicationEvents_OnCloseViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnActivateView(
    [In] IRxApplicationEvents_OnActivateViewEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnActivateViewEventHandler IRxApplicationEvents_Event_OnActivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnActivateView(
    [In] IRxApplicationEvents_OnActivateViewEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnDeactivateViewEventHandler IRxApplicationEvents_Event_OnDeactivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnDeactivateView(
    [In] IRxApplicationEvents_OnDeactivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnDeactivateView(
    [In] IRxApplicationEvents_OnDeactivateViewEventHandler obj0);

  public virtual extern event IRxApplicationEvents_OnQuitEventHandler IRxApplicationEvents_Event_OnQuit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_add_OnQuit(
    [In] IRxApplicationEvents_OnQuitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxApplicationEvents_Event_remove_OnQuit(
    [In] IRxApplicationEvents_OnQuitEventHandler obj0);
}
