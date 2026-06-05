// Decompiled with JetBrains decompiler
// Type: Inventor.UserInputEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class UserInputEventsSink_SinkHelper : UserInputEventsSink
{
  public UserInputEventsSink_OnStartCommandEventHandler m_OnStartCommandDelegate;
  public UserInputEventsSink_OnActivateCommandEventHandler m_OnActivateCommandDelegate;
  public UserInputEventsSink_OnTerminateCommandEventHandler m_OnTerminateCommandDelegate;
  public UserInputEventsSink_OnStopCommandEventHandler m_OnStopCommandDelegate;
  public UserInputEventsSink_OnContextMenuOldEventHandler m_OnContextMenuOldDelegate;
  public UserInputEventsSink_OnDragEventHandler m_OnDragDelegate;
  public UserInputEventsSink_OnContextMenuEventHandler m_OnContextMenuDelegate;
  public UserInputEventsSink_OnDoubleClickEventHandler m_OnDoubleClickDelegate;
  public UserInputEventsSink_OnDeleteKeyUpEventHandler m_OnDeleteKeyUpDelegate;
  public UserInputEventsSink_OnPreSelectEventHandler m_OnPreSelectDelegate;
  public UserInputEventsSink_OnStopPreSelectEventHandler m_OnStopPreSelectDelegate;
  public UserInputEventsSink_OnSelectEventHandler m_OnSelectDelegate;
  public UserInputEventsSink_OnUnSelectEventHandler m_OnUnSelectDelegate;
  public UserInputEventsSink_OnRadialMarkingMenuEventHandler m_OnRadialMarkingMenuDelegate;
  public UserInputEventsSink_OnLinearMarkingMenuEventHandler m_OnLinearMarkingMenuDelegate;
  public UserInputEventsSink_OnContextualMiniToolbarEventHandler m_OnContextualMiniToolbarDelegate;
  public UserInputEventsSink_OnMarkTutorialCommandEventHandler m_OnMarkTutorialCommandDelegate;
  public int m_dwCookie;

  public virtual void OnStartCommand([In] CommandIDEnum obj0)
  {
    if (this.m_OnStartCommandDelegate == null)
      return;
    this.m_OnStartCommandDelegate(obj0);
  }

  public virtual void OnActivateCommand([In] string obj0, [In] NameValueMap obj1)
  {
    if (this.m_OnActivateCommandDelegate == null)
      return;
    this.m_OnActivateCommandDelegate(obj0, obj1);
  }

  public virtual void OnTerminateCommand([In] string obj0, [In] NameValueMap obj1)
  {
    if (this.m_OnTerminateCommandDelegate == null)
      return;
    this.m_OnTerminateCommandDelegate(obj0, obj1);
  }

  public virtual void OnStopCommand([In] CommandIDEnum obj0)
  {
    if (this.m_OnStopCommandDelegate == null)
      return;
    this.m_OnStopCommandDelegate(obj0);
  }

  public virtual void OnContextMenuOld(
    [In] SelectionDeviceEnum obj0,
    [In] NameValueMap obj1,
    [In] CommandBar obj2)
  {
    if (this.m_OnContextMenuOldDelegate == null)
      return;
    this.m_OnContextMenuOldDelegate(obj0, obj1, obj2);
  }

  public virtual void OnDrag(
    [In] DragStateEnum obj0,
    [In] ShiftStateEnum obj1,
    [In] Point obj2,
    [In] Point2d obj3,
    [In] View obj4,
    [In] NameValueMap obj5,
    [In] ref HandlingCodeEnum obj6)
  {
    if (this.m_OnDragDelegate == null)
      return;
    this.m_OnDragDelegate(obj0, obj1, obj2, obj3, obj4, obj5, out obj6);
  }

  public virtual void OnContextMenu([In] SelectionDeviceEnum obj0, [In] NameValueMap obj1, [In] CommandBar obj2)
  {
    if (this.m_OnContextMenuDelegate == null)
      return;
    this.m_OnContextMenuDelegate(obj0, obj1, obj2);
  }

  public virtual void OnDoubleClick(
    [In] ObjectsEnumerator obj0,
    [In] SelectionDeviceEnum obj1,
    [In] MouseButtonEnum obj2,
    [In] ShiftStateEnum obj3,
    [In] Point obj4,
    [In] Point2d obj5,
    [In] View obj6,
    [In] NameValueMap obj7,
    [In] ref HandlingCodeEnum obj8)
  {
    if (this.m_OnDoubleClickDelegate == null)
      return;
    this.m_OnDoubleClickDelegate(obj0, obj1, obj2, obj3, obj4, obj5, obj6, obj7, out obj8);
  }

  public virtual void OnDeleteKeyUp(
    [In] ObjectsEnumerator obj0,
    [In] SelectionDeviceEnum obj1,
    [In] View obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnDeleteKeyUpDelegate == null)
      return;
    this.m_OnDeleteKeyUpDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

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

  public virtual void OnStopPreSelect([In] Point obj0, [In] Point2d obj1, [In] View obj2)
  {
    if (this.m_OnStopPreSelectDelegate == null)
      return;
    this.m_OnStopPreSelectDelegate(obj0, obj1, obj2);
  }

  public virtual void OnSelect(
    [In] ObjectsEnumerator obj0,
    [In] ref ObjectCollection obj1,
    [In] SelectionDeviceEnum obj2,
    [In] Point obj3,
    [In] Point2d obj4,
    [In] View obj5)
  {
    if (this.m_OnSelectDelegate == null)
      return;
    this.m_OnSelectDelegate(obj0, ref obj1, obj2, obj3, obj4, obj5);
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

  public virtual void OnRadialMarkingMenu(
    [In] ObjectsEnumerator obj0,
    [In] SelectionDeviceEnum obj1,
    [In] RadialMarkingMenu obj2,
    [In] NameValueMap obj3)
  {
    if (this.m_OnRadialMarkingMenuDelegate == null)
      return;
    this.m_OnRadialMarkingMenuDelegate(obj0, obj1, obj2, obj3);
  }

  public virtual void OnLinearMarkingMenu(
    [In] ObjectsEnumerator obj0,
    [In] SelectionDeviceEnum obj1,
    [In] CommandControls obj2,
    [In] NameValueMap obj3)
  {
    if (this.m_OnLinearMarkingMenuDelegate == null)
      return;
    this.m_OnLinearMarkingMenuDelegate(obj0, obj1, obj2, obj3);
  }

  public virtual void OnContextualMiniToolbar(
    [In] ObjectsEnumerator obj0,
    [In] NameValueMap obj1,
    [In] NameValueMap obj2)
  {
    if (this.m_OnContextualMiniToolbarDelegate == null)
      return;
    this.m_OnContextualMiniToolbarDelegate(obj0, obj1, obj2);
  }

  public virtual void OnMarkTutorialCommand(
    [In] string obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnMarkTutorialCommandDelegate == null)
      return;
    this.m_OnMarkTutorialCommandDelegate(obj0, obj1, out obj2);
  }

  internal UserInputEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnStartCommandDelegate = (UserInputEventsSink_OnStartCommandEventHandler) null;
    this.m_OnActivateCommandDelegate = (UserInputEventsSink_OnActivateCommandEventHandler) null;
    this.m_OnTerminateCommandDelegate = (UserInputEventsSink_OnTerminateCommandEventHandler) null;
    this.m_OnStopCommandDelegate = (UserInputEventsSink_OnStopCommandEventHandler) null;
    this.m_OnContextMenuOldDelegate = (UserInputEventsSink_OnContextMenuOldEventHandler) null;
    this.m_OnDragDelegate = (UserInputEventsSink_OnDragEventHandler) null;
    this.m_OnContextMenuDelegate = (UserInputEventsSink_OnContextMenuEventHandler) null;
    this.m_OnDoubleClickDelegate = (UserInputEventsSink_OnDoubleClickEventHandler) null;
    this.m_OnDeleteKeyUpDelegate = (UserInputEventsSink_OnDeleteKeyUpEventHandler) null;
    this.m_OnPreSelectDelegate = (UserInputEventsSink_OnPreSelectEventHandler) null;
    this.m_OnStopPreSelectDelegate = (UserInputEventsSink_OnStopPreSelectEventHandler) null;
    this.m_OnSelectDelegate = (UserInputEventsSink_OnSelectEventHandler) null;
    this.m_OnUnSelectDelegate = (UserInputEventsSink_OnUnSelectEventHandler) null;
    this.m_OnRadialMarkingMenuDelegate = (UserInputEventsSink_OnRadialMarkingMenuEventHandler) null;
    this.m_OnLinearMarkingMenuDelegate = (UserInputEventsSink_OnLinearMarkingMenuEventHandler) null;
    this.m_OnContextualMiniToolbarDelegate = (UserInputEventsSink_OnContextualMiniToolbarEventHandler) null;
    this.m_OnMarkTutorialCommandDelegate = (UserInputEventsSink_OnMarkTutorialCommandEventHandler) null;
  }
}
