// Decompiled with JetBrains decompiler
// Type: Inventor.ManipulatorEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class ManipulatorEventsSink_SinkHelper : ManipulatorEventsSink
{
  public ManipulatorEventsSink_OnManipulatorElementSelectionChangeEventHandler m_OnManipulatorElementSelectionChangeDelegate;
  public ManipulatorEventsSink_OnStartDragEventHandler m_OnStartDragDelegate;
  public ManipulatorEventsSink_OnEndDragEventHandler m_OnEndDragDelegate;
  public ManipulatorEventsSink_OnDragEventHandler m_OnDragDelegate;
  public int m_dwCookie;

  public virtual void OnManipulatorElementSelectionChange(
    [In] ManipulatorElementEnum obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnManipulatorElementSelectionChangeDelegate == null)
      return;
    this.m_OnManipulatorElementSelectionChangeDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnStartDrag(
    [In] ManipulatorElementEnum obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnStartDragDelegate == null)
      return;
    this.m_OnStartDragDelegate(obj0, obj1, obj2, out obj3);
  }

  public virtual void OnEndDrag(
    [In] ManipulatorElementEnum obj0,
    [In] object obj1,
    [In] Matrix obj2,
    [In] EventTimingEnum obj3,
    [In] NameValueMap obj4,
    [In] ref HandlingCodeEnum obj5)
  {
    if (this.m_OnEndDragDelegate == null)
      return;
    this.m_OnEndDragDelegate(obj0, obj1, obj2, obj3, obj4, out obj5);
  }

  public virtual void OnDrag(
    [In] ManipulatorElementEnum obj0,
    [In] object obj1,
    [In] Matrix obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnDragDelegate == null)
      return;
    this.m_OnDragDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  internal ManipulatorEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnManipulatorElementSelectionChangeDelegate = (ManipulatorEventsSink_OnManipulatorElementSelectionChangeEventHandler) null;
    this.m_OnStartDragDelegate = (ManipulatorEventsSink_OnStartDragEventHandler) null;
    this.m_OnEndDragDelegate = (ManipulatorEventsSink_OnEndDragEventHandler) null;
    this.m_OnDragDelegate = (ManipulatorEventsSink_OnDragEventHandler) null;
  }
}
