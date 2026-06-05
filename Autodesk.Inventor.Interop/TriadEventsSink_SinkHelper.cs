// Decompiled with JetBrains decompiler
// Type: Inventor.TriadEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class TriadEventsSink_SinkHelper : TriadEventsSink
{
  public TriadEventsSink_OnActivateEventHandler m_OnActivateDelegate;
  public TriadEventsSink_OnEndMoveEventHandler m_OnEndMoveDelegate;
  public TriadEventsSink_OnMoveEventHandler m_OnMoveDelegate;
  public TriadEventsSink_OnEndSequenceEventHandler m_OnEndSequenceDelegate;
  public TriadEventsSink_OnStartSequenceEventHandler m_OnStartSequenceDelegate;
  public TriadEventsSink_OnMoveTriadOnlyToggleEventHandler m_OnMoveTriadOnlyToggleDelegate;
  public TriadEventsSink_OnStartMoveEventHandler m_OnStartMoveDelegate;
  public TriadEventsSink_OnTerminateEventHandler m_OnTerminateDelegate;
  public TriadEventsSink_OnSegmentSelectionChangeEventHandler m_OnSegmentSelectionChangeDelegate;
  public TriadEventsSink_OnEndSequence2EventHandler m_OnEndSequence2Delegate;
  public TriadEventsSink_OnTerminate2EventHandler m_OnTerminate2Delegate;
  public TriadEventsSink_OnMoveTriadOnlyToggle2EventHandler m_OnMoveTriadOnlyToggle2Delegate;
  public int m_dwCookie;

  public virtual void OnActivate([In] NameValueMap obj0, [In] ref HandlingCodeEnum obj1)
  {
    if (this.m_OnActivateDelegate == null)
      return;
    this.m_OnActivateDelegate(obj0, out obj1);
  }

  public virtual void OnEndMove(
    [In] TriadSegmentEnum obj0,
    [In] ShiftStateEnum obj1,
    [In] Matrix obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnEndMoveDelegate == null)
      return;
    this.m_OnEndMoveDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnMove(
    [In] TriadSegmentEnum obj0,
    [In] ShiftStateEnum obj1,
    [In] Matrix obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnMoveDelegate == null)
      return;
    this.m_OnMoveDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnEndSequence(
    [In] bool obj0,
    [In] Matrix obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnEndSequenceDelegate == null)
      return;
    this.m_OnEndSequenceDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnStartSequence([In] Matrix obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnStartSequenceDelegate == null)
      return;
    this.m_OnStartSequenceDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnMoveTriadOnlyToggle(
    [In] bool obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnMoveTriadOnlyToggleDelegate == null)
      return;
    this.m_OnMoveTriadOnlyToggleDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnStartMove(
    [In] TriadSegmentEnum obj0,
    [In] ShiftStateEnum obj1,
    [In] Matrix obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnStartMoveDelegate == null)
      return;
    this.m_OnStartMoveDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnTerminate([In] bool obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnTerminateDelegate == null)
      return;
    this.m_OnTerminateDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnSegmentSelectionChange(
    [In] TriadSegmentEnum obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnSegmentSelectionChangeDelegate == null)
      return;
    this.m_OnSegmentSelectionChangeDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnEndSequence2(
    [In] ref bool obj0,
    [In] Matrix obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnEndSequence2Delegate == null)
      return;
    this.m_OnEndSequence2Delegate(ref obj0, obj1, obj2, out obj3);
  }

  public virtual void OnTerminate2([In] ref bool obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnTerminate2Delegate == null)
      return;
    this.m_OnTerminate2Delegate(ref obj0, obj1, out obj2);
  }

  public virtual void OnMoveTriadOnlyToggle2(
    [In] ref bool obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnMoveTriadOnlyToggle2Delegate == null)
      return;
    this.m_OnMoveTriadOnlyToggle2Delegate(ref obj0, obj1, obj2, out obj3);
  }

  internal TriadEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnActivateDelegate = (TriadEventsSink_OnActivateEventHandler) null;
    this.m_OnEndMoveDelegate = (TriadEventsSink_OnEndMoveEventHandler) null;
    this.m_OnMoveDelegate = (TriadEventsSink_OnMoveEventHandler) null;
    this.m_OnEndSequenceDelegate = (TriadEventsSink_OnEndSequenceEventHandler) null;
    this.m_OnStartSequenceDelegate = (TriadEventsSink_OnStartSequenceEventHandler) null;
    this.m_OnMoveTriadOnlyToggleDelegate = (TriadEventsSink_OnMoveTriadOnlyToggleEventHandler) null;
    this.m_OnStartMoveDelegate = (TriadEventsSink_OnStartMoveEventHandler) null;
    this.m_OnTerminateDelegate = (TriadEventsSink_OnTerminateEventHandler) null;
    this.m_OnSegmentSelectionChangeDelegate = (TriadEventsSink_OnSegmentSelectionChangeEventHandler) null;
    this.m_OnEndSequence2Delegate = (TriadEventsSink_OnEndSequence2EventHandler) null;
    this.m_OnTerminate2Delegate = (TriadEventsSink_OnTerminate2EventHandler) null;
    this.m_OnMoveTriadOnlyToggle2Delegate = (TriadEventsSink_OnMoveTriadOnlyToggle2EventHandler) null;
  }
}
