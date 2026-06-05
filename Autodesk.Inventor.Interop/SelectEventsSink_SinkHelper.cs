// Decompiled with JetBrains decompiler
// Type: Inventor.SelectEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class SelectEventsSink_SinkHelper : SelectEventsSink
{
  public SelectEventsSink_OnPreSelectEventHandler m_OnPreSelectDelegate;
  public SelectEventsSink_OnPreSelectMouseMoveEventHandler m_OnPreSelectMouseMoveDelegate;
  public SelectEventsSink_OnStopPreSelectEventHandler m_OnStopPreSelectDelegate;
  public SelectEventsSink_OnSelectEventHandler m_OnSelectDelegate;
  public SelectEventsSink_OnUnSelectEventHandler m_OnUnSelectDelegate;
  public int m_dwCookie;

  public virtual void OnPreSelect(
    [In] ref object obj0,
    [In] ref bool obj1,
    [In] ref ObjectCollection obj2,
    [In] SelectionDeviceEnum obj3,
    [In] Point obj4,
    [In] Point2d obj5,
    [In] View obj6)
  {
    if (this.m_OnPreSelectDelegate == null)
      return;
    this.m_OnPreSelectDelegate(ref obj0, out obj1, ref obj2, obj3, obj4, obj5, obj6);
  }

  public virtual void OnPreSelectMouseMove([In] object obj0, [In] Point obj1, [In] Point2d obj2, [In] View obj3)
  {
    if (this.m_OnPreSelectMouseMoveDelegate == null)
      return;
    this.m_OnPreSelectMouseMoveDelegate(obj0, obj1, obj2, obj3);
  }

  public virtual void OnStopPreSelect([In] Point obj0, [In] Point2d obj1, [In] View obj2)
  {
    if (this.m_OnStopPreSelectDelegate == null)
      return;
    this.m_OnStopPreSelectDelegate(obj0, obj1, obj2);
  }

  public virtual void OnSelect(
    [In] ObjectsEnumerator obj0,
    [In] SelectionDeviceEnum obj1,
    [In] Point obj2,
    [In] Point2d obj3,
    [In] View obj4)
  {
    if (this.m_OnSelectDelegate == null)
      return;
    this.m_OnSelectDelegate(obj0, obj1, obj2, obj3, obj4);
  }

  public virtual void OnUnSelect(
    [In] ObjectsEnumerator obj0,
    [In] SelectionDeviceEnum obj1,
    [In] Point obj2,
    [In] Point2d obj3,
    [In] View obj4)
  {
    if (this.m_OnUnSelectDelegate == null)
      return;
    this.m_OnUnSelectDelegate(obj0, obj1, obj2, obj3, obj4);
  }

  internal SelectEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnPreSelectDelegate = (SelectEventsSink_OnPreSelectEventHandler) null;
    this.m_OnPreSelectMouseMoveDelegate = (SelectEventsSink_OnPreSelectMouseMoveEventHandler) null;
    this.m_OnStopPreSelectDelegate = (SelectEventsSink_OnStopPreSelectEventHandler) null;
    this.m_OnSelectDelegate = (SelectEventsSink_OnSelectEventHandler) null;
    this.m_OnUnSelectDelegate = (SelectEventsSink_OnUnSelectEventHandler) null;
  }
}
