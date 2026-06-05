// Decompiled with JetBrains decompiler
// Type: Inventor.InteractionEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class InteractionEventsSink_SinkHelper : InteractionEventsSink
{
  public InteractionEventsSink_OnActivateEventHandler m_OnActivateDelegate;
  public InteractionEventsSink_OnTerminateEventHandler m_OnTerminateDelegate;
  public InteractionEventsSink_OnSuspendEventHandler m_OnSuspendDelegate;
  public InteractionEventsSink_OnResumeEventHandler m_OnResumeDelegate;
  public InteractionEventsSink_OnHelpEventHandler m_OnHelpDelegate;
  public int m_dwCookie;

  public virtual void OnActivate()
  {
    if (this.m_OnActivateDelegate == null)
      return;
    this.m_OnActivateDelegate();
  }

  public virtual void OnTerminate()
  {
    if (this.m_OnTerminateDelegate == null)
      return;
    this.m_OnTerminateDelegate();
  }

  public virtual void OnSuspend()
  {
    if (this.m_OnSuspendDelegate == null)
      return;
    this.m_OnSuspendDelegate();
  }

  public virtual void OnResume()
  {
    if (this.m_OnResumeDelegate == null)
      return;
    this.m_OnResumeDelegate();
  }

  public virtual void OnHelp([In] EventTimingEnum obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnHelpDelegate == null)
      return;
    this.m_OnHelpDelegate(obj0, obj1, out obj2);
  }

  internal InteractionEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnActivateDelegate = (InteractionEventsSink_OnActivateEventHandler) null;
    this.m_OnTerminateDelegate = (InteractionEventsSink_OnTerminateEventHandler) null;
    this.m_OnSuspendDelegate = (InteractionEventsSink_OnSuspendEventHandler) null;
    this.m_OnResumeDelegate = (InteractionEventsSink_OnResumeEventHandler) null;
    this.m_OnHelpDelegate = (InteractionEventsSink_OnHelpEventHandler) null;
  }
}
