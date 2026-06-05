// Decompiled with JetBrains decompiler
// Type: Inventor.IRxDocumentEvents_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class IRxDocumentEvents_SinkHelper : IRxDocumentEvents
{
  public IRxDocumentEvents_OnSaveEventHandler m_OnSaveDelegate;
  public IRxDocumentEvents_OnCloseEventHandler m_OnCloseDelegate;
  public IRxDocumentEvents_OnActivateEventHandler m_OnActivateDelegate;
  public IRxDocumentEvents_OnDeactivateEventHandler m_OnDeactivateDelegate;
  public IRxDocumentEvents_OnNewViewEventHandler m_OnNewViewDelegate;
  public IRxDocumentEvents_OnCloseViewEventHandler m_OnCloseViewDelegate;
  public IRxDocumentEvents_OnActivateViewEventHandler m_OnActivateViewDelegate;
  public IRxDocumentEvents_OnDeactivateViewEventHandler m_OnDeactivateViewDelegate;
  public int m_dwCookie;

  public virtual void OnSave([In] EventTimingEnum obj0)
  {
    if (this.m_OnSaveDelegate == null)
      return;
    this.m_OnSaveDelegate(obj0);
  }

  public virtual void OnClose([In] EventTimingEnum obj0)
  {
    if (this.m_OnCloseDelegate == null)
      return;
    this.m_OnCloseDelegate(obj0);
  }

  public virtual void OnActivate()
  {
    if (this.m_OnActivateDelegate == null)
      return;
    this.m_OnActivateDelegate();
  }

  public virtual void OnDeactivate()
  {
    if (this.m_OnDeactivateDelegate == null)
      return;
    this.m_OnDeactivateDelegate();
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

  internal IRxDocumentEvents_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnSaveDelegate = (IRxDocumentEvents_OnSaveEventHandler) null;
    this.m_OnCloseDelegate = (IRxDocumentEvents_OnCloseEventHandler) null;
    this.m_OnActivateDelegate = (IRxDocumentEvents_OnActivateEventHandler) null;
    this.m_OnDeactivateDelegate = (IRxDocumentEvents_OnDeactivateEventHandler) null;
    this.m_OnNewViewDelegate = (IRxDocumentEvents_OnNewViewEventHandler) null;
    this.m_OnCloseViewDelegate = (IRxDocumentEvents_OnCloseViewEventHandler) null;
    this.m_OnActivateViewDelegate = (IRxDocumentEvents_OnActivateViewEventHandler) null;
    this.m_OnDeactivateViewDelegate = (IRxDocumentEvents_OnDeactivateViewEventHandler) null;
  }
}
