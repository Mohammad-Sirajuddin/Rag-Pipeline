// Decompiled with JetBrains decompiler
// Type: Inventor.IRxApplicationEvents_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class IRxApplicationEvents_SinkHelper : IRxApplicationEvents
{
  public IRxApplicationEvents_OnNewDocumentEventHandler m_OnNewDocumentDelegate;
  public IRxApplicationEvents_OnOpenDocumentEventHandler m_OnOpenDocumentDelegate;
  public IRxApplicationEvents_OnSaveDocumentEventHandler m_OnSaveDocumentDelegate;
  public IRxApplicationEvents_OnCloseDocumentEventHandler m_OnCloseDocumentDelegate;
  public IRxApplicationEvents_OnActivateDocumentEventHandler m_OnActivateDocumentDelegate;
  public IRxApplicationEvents_OnDeactivateDocumentEventHandler m_OnDeactivateDocumentDelegate;
  public IRxApplicationEvents_OnNewViewEventHandler m_OnNewViewDelegate;
  public IRxApplicationEvents_OnCloseViewEventHandler m_OnCloseViewDelegate;
  public IRxApplicationEvents_OnActivateViewEventHandler m_OnActivateViewDelegate;
  public IRxApplicationEvents_OnDeactivateViewEventHandler m_OnDeactivateViewDelegate;
  public IRxApplicationEvents_OnQuitEventHandler m_OnQuitDelegate;
  public int m_dwCookie;

  public virtual void OnNewDocument([In] _Document obj0)
  {
    if (this.m_OnNewDocumentDelegate == null)
      return;
    this.m_OnNewDocumentDelegate(obj0);
  }

  public virtual void OnOpenDocument([In] _Document obj0)
  {
    if (this.m_OnOpenDocumentDelegate == null)
      return;
    this.m_OnOpenDocumentDelegate(obj0);
  }

  public virtual void OnSaveDocument([In] _Document obj0, [In] EventTimingEnum obj1)
  {
    if (this.m_OnSaveDocumentDelegate == null)
      return;
    this.m_OnSaveDocumentDelegate(obj0, obj1);
  }

  public virtual void OnCloseDocument([In] _Document obj0, [In] EventTimingEnum obj1)
  {
    if (this.m_OnCloseDocumentDelegate == null)
      return;
    this.m_OnCloseDocumentDelegate(obj0, obj1);
  }

  public virtual void OnActivateDocument([In] _Document obj0)
  {
    if (this.m_OnActivateDocumentDelegate == null)
      return;
    this.m_OnActivateDocumentDelegate(obj0);
  }

  public virtual void OnDeactivateDocument([In] _Document obj0)
  {
    if (this.m_OnDeactivateDocumentDelegate == null)
      return;
    this.m_OnDeactivateDocumentDelegate(obj0);
  }

  public virtual void OnNewView([In] View obj0)
  {
    if (this.m_OnNewViewDelegate == null)
      return;
    this.m_OnNewViewDelegate(obj0);
  }

  public virtual void OnCloseView([In] View obj0)
  {
    if (this.m_OnCloseViewDelegate == null)
      return;
    this.m_OnCloseViewDelegate(obj0);
  }

  public virtual void OnActivateView([In] View obj0)
  {
    if (this.m_OnActivateViewDelegate == null)
      return;
    this.m_OnActivateViewDelegate(obj0);
  }

  public virtual void OnDeactivateView([In] View obj0)
  {
    if (this.m_OnDeactivateViewDelegate == null)
      return;
    this.m_OnDeactivateViewDelegate(obj0);
  }

  public virtual void OnQuit()
  {
    if (this.m_OnQuitDelegate == null)
      return;
    this.m_OnQuitDelegate();
  }

  internal IRxApplicationEvents_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnNewDocumentDelegate = (IRxApplicationEvents_OnNewDocumentEventHandler) null;
    this.m_OnOpenDocumentDelegate = (IRxApplicationEvents_OnOpenDocumentEventHandler) null;
    this.m_OnSaveDocumentDelegate = (IRxApplicationEvents_OnSaveDocumentEventHandler) null;
    this.m_OnCloseDocumentDelegate = (IRxApplicationEvents_OnCloseDocumentEventHandler) null;
    this.m_OnActivateDocumentDelegate = (IRxApplicationEvents_OnActivateDocumentEventHandler) null;
    this.m_OnDeactivateDocumentDelegate = (IRxApplicationEvents_OnDeactivateDocumentEventHandler) null;
    this.m_OnNewViewDelegate = (IRxApplicationEvents_OnNewViewEventHandler) null;
    this.m_OnCloseViewDelegate = (IRxApplicationEvents_OnCloseViewEventHandler) null;
    this.m_OnActivateViewDelegate = (IRxApplicationEvents_OnActivateViewEventHandler) null;
    this.m_OnDeactivateViewDelegate = (IRxApplicationEvents_OnDeactivateViewEventHandler) null;
    this.m_OnQuitDelegate = (IRxApplicationEvents_OnQuitEventHandler) null;
  }
}
