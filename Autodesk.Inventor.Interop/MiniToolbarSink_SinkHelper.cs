// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class MiniToolbarSink_SinkHelper : MiniToolbarSink
{
  public MiniToolbarSink_OnApplyEventHandler m_OnApplyDelegate;
  public MiniToolbarSink_OnCancelEventHandler m_OnCancelDelegate;
  public MiniToolbarSink_OnOKEventHandler m_OnOKDelegate;
  public MiniToolbarSink_OnStartMoveEventHandler m_OnStartMoveDelegate;
  public MiniToolbarSink_OnMoveEventHandler m_OnMoveDelegate;
  public MiniToolbarSink_OnEndMoveEventHandler m_OnEndMoveDelegate;
  public MiniToolbarSink_OnHideEventHandler m_OnHideDelegate;
  public MiniToolbarSink_OnShowEventHandler m_OnShowDelegate;
  public int m_dwCookie;

  public virtual void OnApply()
  {
    if (this.m_OnApplyDelegate == null)
      return;
    this.m_OnApplyDelegate();
  }

  public virtual void OnCancel()
  {
    if (this.m_OnCancelDelegate == null)
      return;
    this.m_OnCancelDelegate();
  }

  public virtual void OnOK()
  {
    if (this.m_OnOKDelegate == null)
      return;
    this.m_OnOKDelegate();
  }

  public virtual void OnStartMove([In] NameValueMap obj0, [In] ref HandlingCodeEnum obj1)
  {
    if (this.m_OnStartMoveDelegate == null)
      return;
    this.m_OnStartMoveDelegate(obj0, out obj1);
  }

  public virtual void OnMove([In] NameValueMap obj0, [In] ref HandlingCodeEnum obj1)
  {
    if (this.m_OnMoveDelegate == null)
      return;
    this.m_OnMoveDelegate(obj0, out obj1);
  }

  public virtual void OnEndMove([In] NameValueMap obj0, [In] ref HandlingCodeEnum obj1)
  {
    if (this.m_OnEndMoveDelegate == null)
      return;
    this.m_OnEndMoveDelegate(obj0, out obj1);
  }

  public virtual void OnHide([In] EventTimingEnum obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnHideDelegate == null)
      return;
    this.m_OnHideDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnShow([In] EventTimingEnum obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnShowDelegate == null)
      return;
    this.m_OnShowDelegate(obj0, obj1, out obj2);
  }

  internal MiniToolbarSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnApplyDelegate = (MiniToolbarSink_OnApplyEventHandler) null;
    this.m_OnCancelDelegate = (MiniToolbarSink_OnCancelEventHandler) null;
    this.m_OnOKDelegate = (MiniToolbarSink_OnOKEventHandler) null;
    this.m_OnStartMoveDelegate = (MiniToolbarSink_OnStartMoveEventHandler) null;
    this.m_OnMoveDelegate = (MiniToolbarSink_OnMoveEventHandler) null;
    this.m_OnEndMoveDelegate = (MiniToolbarSink_OnEndMoveEventHandler) null;
    this.m_OnHideDelegate = (MiniToolbarSink_OnHideEventHandler) null;
    this.m_OnShowDelegate = (MiniToolbarSink_OnShowEventHandler) null;
  }
}
