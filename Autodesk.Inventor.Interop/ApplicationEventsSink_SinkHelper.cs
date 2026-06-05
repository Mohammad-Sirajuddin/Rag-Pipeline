// Decompiled with JetBrains decompiler
// Type: Inventor.ApplicationEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class ApplicationEventsSink_SinkHelper : ApplicationEventsSink
{
  public ApplicationEventsSink_OnNewDocumentEventHandler m_OnNewDocumentDelegate;
  public ApplicationEventsSink_OnInitializeDocumentEventHandler m_OnInitializeDocumentDelegate;
  public ApplicationEventsSink_OnOpenDocumentEventHandler m_OnOpenDocumentDelegate;
  public ApplicationEventsSink_OnSaveDocumentEventHandler m_OnSaveDocumentDelegate;
  public ApplicationEventsSink_OnCloseDocumentEventHandler m_OnCloseDocumentDelegate;
  public ApplicationEventsSink_OnTerminateDocumentEventHandler m_OnTerminateDocumentDelegate;
  public ApplicationEventsSink_OnActivateDocumentEventHandler m_OnActivateDocumentDelegate;
  public ApplicationEventsSink_OnDeactivateDocumentEventHandler m_OnDeactivateDocumentDelegate;
  public ApplicationEventsSink_OnUndoOpenDocumentEventHandler m_OnUndoOpenDocumentDelegate;
  public ApplicationEventsSink_OnNewViewEventHandler m_OnNewViewDelegate;
  public ApplicationEventsSink_OnDisplayModeChangeEventHandler m_OnDisplayModeChangeDelegate;
  public ApplicationEventsSink_OnCloseViewEventHandler m_OnCloseViewDelegate;
  public ApplicationEventsSink_OnActivateViewEventHandler m_OnActivateViewDelegate;
  public ApplicationEventsSink_OnDeactivateViewEventHandler m_OnDeactivateViewDelegate;
  public ApplicationEventsSink_OnNewWebViewEventHandler m_OnNewWebViewDelegate;
  public ApplicationEventsSink_OnCloseWebViewEventHandler m_OnCloseWebViewDelegate;
  public ApplicationEventsSink_OnActivateWebViewEventHandler m_OnActivateWebViewDelegate;
  public ApplicationEventsSink_OnDeactivateWebViewEventHandler m_OnDeactivateWebViewDelegate;
  public ApplicationEventsSink_OnWebViewActEventHandler m_OnWebViewActDelegate;
  public ApplicationEventsSink_OnQuitEventHandler m_OnQuitDelegate;
  public ApplicationEventsSink_OnNewEditObjectEventHandler m_OnNewEditObjectDelegate;
  public ApplicationEventsSink_OnTranslateDocumentEventHandler m_OnTranslateDocumentDelegate;
  public ApplicationEventsSink_OnActiveProjectChangedEventHandler m_OnActiveProjectChangedDelegate;
  public ApplicationEventsSink_OnProjectDeletedEventHandler m_OnProjectDeletedDelegate;
  public ApplicationEventsSink_OnProjectRenamedEventHandler m_OnProjectRenamedDelegate;
  public ApplicationEventsSink_OnProjectAddedEventHandler m_OnProjectAddedDelegate;
  public ApplicationEventsSink_OnDocumentChangeEventHandler m_OnDocumentChangeDelegate;
  public ApplicationEventsSink_OnReadyEventHandler m_OnReadyDelegate;
  public ApplicationEventsSink_OnMigrateDocumentEventHandler m_OnMigrateDocumentDelegate;
  public ApplicationEventsSink_OnRestart32BitHostEventHandler m_OnRestart32BitHostDelegate;
  public ApplicationEventsSink_OnApplicationOptionChangeEventHandler m_OnApplicationOptionChangeDelegate;
  public ApplicationEventsSink_OnMoveApplicationWindowEventHandler m_OnMoveApplicationWindowDelegate;
  public ApplicationEventsSink_OnResizeApplicationWindowEventHandler m_OnResizeApplicationWindowDelegate;
  public ApplicationEventsSink_OnMoveViewEventHandler m_OnMoveViewDelegate;
  public ApplicationEventsSink_OnResizeViewEventHandler m_OnResizeViewDelegate;
  public int m_dwCookie;

  public virtual void OnNewDocument(
    [In] _Document obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnNewDocumentDelegate == null)
      return;
    this.m_OnNewDocumentDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnInitializeDocument(
    [In] _Document obj0,
    [In] string obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnInitializeDocumentDelegate == null)
      return;
    this.m_OnInitializeDocumentDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnOpenDocument(
    [In] _Document obj0,
    [In] string obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnOpenDocumentDelegate == null)
      return;
    this.m_OnOpenDocumentDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnSaveDocument(
    [In] _Document obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnSaveDocumentDelegate == null)
      return;
    this.m_OnSaveDocumentDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnCloseDocument(
    [In] _Document obj0,
    [In] string obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnCloseDocumentDelegate == null)
      return;
    this.m_OnCloseDocumentDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnTerminateDocument(
    [In] _Document obj0,
    [In] string obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnTerminateDocumentDelegate == null)
      return;
    this.m_OnTerminateDocumentDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnActivateDocument(
    [In] _Document obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnActivateDocumentDelegate == null)
      return;
    this.m_OnActivateDocumentDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnDeactivateDocument(
    [In] _Document obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnDeactivateDocumentDelegate == null)
      return;
    this.m_OnDeactivateDocumentDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnUndoOpenDocument(
    [In] _Document obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnUndoOpenDocumentDelegate == null)
      return;
    this.m_OnUndoOpenDocumentDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnNewView(
    [In] View obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnNewViewDelegate == null)
      return;
    this.m_OnNewViewDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnDisplayModeChange(
    [In] View obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnDisplayModeChangeDelegate == null)
      return;
    this.m_OnDisplayModeChangeDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnCloseView(
    [In] View obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnCloseViewDelegate == null)
      return;
    this.m_OnCloseViewDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnActivateView(
    [In] View obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnActivateViewDelegate == null)
      return;
    this.m_OnActivateViewDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnDeactivateView(
    [In] View obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnDeactivateViewDelegate == null)
      return;
    this.m_OnDeactivateViewDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnNewWebView(
    [In] WebView obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnNewWebViewDelegate == null)
      return;
    this.m_OnNewWebViewDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnCloseWebView(
    [In] WebView obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnCloseWebViewDelegate == null)
      return;
    this.m_OnCloseWebViewDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnActivateWebView(
    [In] WebView obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnActivateWebViewDelegate == null)
      return;
    this.m_OnActivateWebViewDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnDeactivateWebView(
    [In] WebView obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnDeactivateWebViewDelegate == null)
      return;
    this.m_OnDeactivateWebViewDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnWebViewAct(
    [In] WebView obj0,
    [In] string obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnWebViewActDelegate == null)
      return;
    this.m_OnWebViewActDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnQuit([In] EventTimingEnum obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnQuitDelegate == null)
      return;
    this.m_OnQuitDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnNewEditObject(
    [In] object obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnNewEditObjectDelegate == null)
      return;
    this.m_OnNewEditObjectDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnTranslateDocument(
    [In] bool obj0,
    [In] _Document obj1,
    [In] string obj2,
    [In] EventTimingEnum obj3,
    [In] NameValueMap obj4,
    [In] ref HandlingCodeEnum obj5)
  {
    if (this.m_OnTranslateDocumentDelegate == null)
      return;
    this.m_OnTranslateDocumentDelegate(obj0, obj1, obj2, obj3, obj4, out obj5);
  }

  public virtual void OnActiveProjectChanged(
    [In] DesignProject obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnActiveProjectChangedDelegate == null)
      return;
    this.m_OnActiveProjectChangedDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnProjectDeleted(
    [In] DesignProject obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnProjectDeletedDelegate == null)
      return;
    this.m_OnProjectDeletedDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnProjectRenamed(
    [In] DesignProject obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnProjectRenamedDelegate == null)
      return;
    this.m_OnProjectRenamedDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnProjectAdded(
    [In] DesignProject obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnProjectAddedDelegate == null)
      return;
    this.m_OnProjectAddedDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnDocumentChange(
    [In] _Document obj0,
    [In] EventTimingEnum obj1,
    [In] CommandTypesEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnDocumentChangeDelegate == null)
      return;
    this.m_OnDocumentChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnReady([In] EventTimingEnum obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnReadyDelegate == null)
      return;
    this.m_OnReadyDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnMigrateDocument(
    [In] _Document obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnMigrateDocumentDelegate == null)
      return;
    this.m_OnMigrateDocumentDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnRestart32BitHost(
    [In] EventTimingEnum obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnRestart32BitHostDelegate == null)
      return;
    this.m_OnRestart32BitHostDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnApplicationOptionChange(
    [In] EventTimingEnum obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnApplicationOptionChangeDelegate == null)
      return;
    this.m_OnApplicationOptionChangeDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnMoveApplicationWindow(
    [In] Application obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnMoveApplicationWindowDelegate == null)
      return;
    this.m_OnMoveApplicationWindowDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnResizeApplicationWindow(
    [In] Application obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnResizeApplicationWindowDelegate == null)
      return;
    this.m_OnResizeApplicationWindowDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnMoveView(
    [In] View obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnMoveViewDelegate == null)
      return;
    this.m_OnMoveViewDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnResizeView(
    [In] View obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnResizeViewDelegate == null)
      return;
    this.m_OnResizeViewDelegate(obj0, obj1, obj2, out obj3);
  }

  internal ApplicationEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnNewDocumentDelegate = (ApplicationEventsSink_OnNewDocumentEventHandler) null;
    this.m_OnInitializeDocumentDelegate = (ApplicationEventsSink_OnInitializeDocumentEventHandler) null;
    this.m_OnOpenDocumentDelegate = (ApplicationEventsSink_OnOpenDocumentEventHandler) null;
    this.m_OnSaveDocumentDelegate = (ApplicationEventsSink_OnSaveDocumentEventHandler) null;
    this.m_OnCloseDocumentDelegate = (ApplicationEventsSink_OnCloseDocumentEventHandler) null;
    this.m_OnTerminateDocumentDelegate = (ApplicationEventsSink_OnTerminateDocumentEventHandler) null;
    this.m_OnActivateDocumentDelegate = (ApplicationEventsSink_OnActivateDocumentEventHandler) null;
    this.m_OnDeactivateDocumentDelegate = (ApplicationEventsSink_OnDeactivateDocumentEventHandler) null;
    this.m_OnUndoOpenDocumentDelegate = (ApplicationEventsSink_OnUndoOpenDocumentEventHandler) null;
    this.m_OnNewViewDelegate = (ApplicationEventsSink_OnNewViewEventHandler) null;
    this.m_OnDisplayModeChangeDelegate = (ApplicationEventsSink_OnDisplayModeChangeEventHandler) null;
    this.m_OnCloseViewDelegate = (ApplicationEventsSink_OnCloseViewEventHandler) null;
    this.m_OnActivateViewDelegate = (ApplicationEventsSink_OnActivateViewEventHandler) null;
    this.m_OnDeactivateViewDelegate = (ApplicationEventsSink_OnDeactivateViewEventHandler) null;
    this.m_OnNewWebViewDelegate = (ApplicationEventsSink_OnNewWebViewEventHandler) null;
    this.m_OnCloseWebViewDelegate = (ApplicationEventsSink_OnCloseWebViewEventHandler) null;
    this.m_OnActivateWebViewDelegate = (ApplicationEventsSink_OnActivateWebViewEventHandler) null;
    this.m_OnDeactivateWebViewDelegate = (ApplicationEventsSink_OnDeactivateWebViewEventHandler) null;
    this.m_OnWebViewActDelegate = (ApplicationEventsSink_OnWebViewActEventHandler) null;
    this.m_OnQuitDelegate = (ApplicationEventsSink_OnQuitEventHandler) null;
    this.m_OnNewEditObjectDelegate = (ApplicationEventsSink_OnNewEditObjectEventHandler) null;
    this.m_OnTranslateDocumentDelegate = (ApplicationEventsSink_OnTranslateDocumentEventHandler) null;
    this.m_OnActiveProjectChangedDelegate = (ApplicationEventsSink_OnActiveProjectChangedEventHandler) null;
    this.m_OnProjectDeletedDelegate = (ApplicationEventsSink_OnProjectDeletedEventHandler) null;
    this.m_OnProjectRenamedDelegate = (ApplicationEventsSink_OnProjectRenamedEventHandler) null;
    this.m_OnProjectAddedDelegate = (ApplicationEventsSink_OnProjectAddedEventHandler) null;
    this.m_OnDocumentChangeDelegate = (ApplicationEventsSink_OnDocumentChangeEventHandler) null;
    this.m_OnReadyDelegate = (ApplicationEventsSink_OnReadyEventHandler) null;
    this.m_OnMigrateDocumentDelegate = (ApplicationEventsSink_OnMigrateDocumentEventHandler) null;
    this.m_OnRestart32BitHostDelegate = (ApplicationEventsSink_OnRestart32BitHostEventHandler) null;
    this.m_OnApplicationOptionChangeDelegate = (ApplicationEventsSink_OnApplicationOptionChangeEventHandler) null;
    this.m_OnMoveApplicationWindowDelegate = (ApplicationEventsSink_OnMoveApplicationWindowEventHandler) null;
    this.m_OnResizeApplicationWindowDelegate = (ApplicationEventsSink_OnResizeApplicationWindowEventHandler) null;
    this.m_OnMoveViewDelegate = (ApplicationEventsSink_OnMoveViewEventHandler) null;
    this.m_OnResizeViewDelegate = (ApplicationEventsSink_OnResizeViewEventHandler) null;
  }
}
