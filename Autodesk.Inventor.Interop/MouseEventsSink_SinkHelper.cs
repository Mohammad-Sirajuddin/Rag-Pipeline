// Decompiled with JetBrains decompiler
// Type: Inventor.MouseEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class MouseEventsSink_SinkHelper : MouseEventsSink
{
  public MouseEventsSink_OnMouseUpEventHandler m_OnMouseUpDelegate;
  public MouseEventsSink_OnMouseDownEventHandler m_OnMouseDownDelegate;
  public MouseEventsSink_OnMouseClickEventHandler m_OnMouseClickDelegate;
  public MouseEventsSink_OnMouseDoubleClickEventHandler m_OnMouseDoubleClickDelegate;
  public MouseEventsSink_OnMouseMoveEventHandler m_OnMouseMoveDelegate;
  public MouseEventsSink_OnMouseLeaveEventHandler m_OnMouseLeaveDelegate;
  public int m_dwCookie;

  public virtual void OnMouseUp(
    [In] MouseButtonEnum obj0,
    [In] ShiftStateEnum obj1,
    [In] Point obj2,
    [In] Point2d obj3,
    [In] View obj4)
  {
    if (this.m_OnMouseUpDelegate == null)
      return;
    this.m_OnMouseUpDelegate(obj0, obj1, obj2, obj3, obj4);
  }

  public virtual void OnMouseDown(
    [In] MouseButtonEnum obj0,
    [In] ShiftStateEnum obj1,
    [In] Point obj2,
    [In] Point2d obj3,
    [In] View obj4)
  {
    if (this.m_OnMouseDownDelegate == null)
      return;
    this.m_OnMouseDownDelegate(obj0, obj1, obj2, obj3, obj4);
  }

  public virtual void OnMouseClick(
    [In] MouseButtonEnum obj0,
    [In] ShiftStateEnum obj1,
    [In] Point obj2,
    [In] Point2d obj3,
    [In] View obj4)
  {
    if (this.m_OnMouseClickDelegate == null)
      return;
    this.m_OnMouseClickDelegate(obj0, obj1, obj2, obj3, obj4);
  }

  public virtual void OnMouseDoubleClick(
    [In] MouseButtonEnum obj0,
    [In] ShiftStateEnum obj1,
    [In] Point obj2,
    [In] Point2d obj3,
    [In] View obj4)
  {
    if (this.m_OnMouseDoubleClickDelegate == null)
      return;
    this.m_OnMouseDoubleClickDelegate(obj0, obj1, obj2, obj3, obj4);
  }

  public virtual void OnMouseMove(
    [In] MouseButtonEnum obj0,
    [In] ShiftStateEnum obj1,
    [In] Point obj2,
    [In] Point2d obj3,
    [In] View obj4)
  {
    if (this.m_OnMouseMoveDelegate == null)
      return;
    this.m_OnMouseMoveDelegate(obj0, obj1, obj2, obj3, obj4);
  }

  public virtual void OnMouseLeave([In] MouseButtonEnum obj0, [In] ShiftStateEnum obj1, [In] View obj2)
  {
    if (this.m_OnMouseLeaveDelegate == null)
      return;
    this.m_OnMouseLeaveDelegate(obj0, obj1, obj2);
  }

  internal MouseEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnMouseUpDelegate = (MouseEventsSink_OnMouseUpEventHandler) null;
    this.m_OnMouseDownDelegate = (MouseEventsSink_OnMouseDownEventHandler) null;
    this.m_OnMouseClickDelegate = (MouseEventsSink_OnMouseClickEventHandler) null;
    this.m_OnMouseDoubleClickDelegate = (MouseEventsSink_OnMouseDoubleClickEventHandler) null;
    this.m_OnMouseMoveDelegate = (MouseEventsSink_OnMouseMoveEventHandler) null;
    this.m_OnMouseLeaveDelegate = (MouseEventsSink_OnMouseLeaveEventHandler) null;
  }
}
