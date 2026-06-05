// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarTextBoxSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class MiniToolbarTextBoxSink_SinkHelper : MiniToolbarTextBoxSink
{
  public MiniToolbarTextBoxSink_OnChangeEventHandler m_OnChangeDelegate;
  public MiniToolbarTextBoxSink_OnEnterEventHandler m_OnEnterDelegate;
  public MiniToolbarTextBoxSink_OnExitEventHandler m_OnExitDelegate;
  public MiniToolbarTextBoxSink_OnItemHoverEndEventHandler m_OnItemHoverEndDelegate;
  public MiniToolbarTextBoxSink_OnItemHoverStartEventHandler m_OnItemHoverStartDelegate;
  public MiniToolbarTextBoxSink_OnItemRemoveEventHandler m_OnItemRemoveDelegate;
  public MiniToolbarTextBoxSink_OnSelectEventHandler m_OnSelectDelegate;
  public int m_dwCookie;

  public virtual void OnChange()
  {
    if (this.m_OnChangeDelegate == null)
      return;
    this.m_OnChangeDelegate();
  }

  public virtual void OnEnter()
  {
    if (this.m_OnEnterDelegate == null)
      return;
    this.m_OnEnterDelegate();
  }

  public virtual void OnExit()
  {
    if (this.m_OnExitDelegate == null)
      return;
    this.m_OnExitDelegate();
  }

  public virtual void OnItemHoverEnd()
  {
    if (this.m_OnItemHoverEndDelegate == null)
      return;
    this.m_OnItemHoverEndDelegate();
  }

  public virtual void OnItemHoverStart()
  {
    if (this.m_OnItemHoverStartDelegate == null)
      return;
    this.m_OnItemHoverStartDelegate();
  }

  public virtual void OnItemRemove()
  {
    if (this.m_OnItemRemoveDelegate == null)
      return;
    this.m_OnItemRemoveDelegate();
  }

  public virtual void OnSelect()
  {
    if (this.m_OnSelectDelegate == null)
      return;
    this.m_OnSelectDelegate();
  }

  internal MiniToolbarTextBoxSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnChangeDelegate = (MiniToolbarTextBoxSink_OnChangeEventHandler) null;
    this.m_OnEnterDelegate = (MiniToolbarTextBoxSink_OnEnterEventHandler) null;
    this.m_OnExitDelegate = (MiniToolbarTextBoxSink_OnExitEventHandler) null;
    this.m_OnItemHoverEndDelegate = (MiniToolbarTextBoxSink_OnItemHoverEndEventHandler) null;
    this.m_OnItemHoverStartDelegate = (MiniToolbarTextBoxSink_OnItemHoverStartEventHandler) null;
    this.m_OnItemRemoveDelegate = (MiniToolbarTextBoxSink_OnItemRemoveEventHandler) null;
    this.m_OnSelectDelegate = (MiniToolbarTextBoxSink_OnSelectEventHandler) null;
  }
}
