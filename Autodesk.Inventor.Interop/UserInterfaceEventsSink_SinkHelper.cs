// Decompiled with JetBrains decompiler
// Type: Inventor.UserInterfaceEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class UserInterfaceEventsSink_SinkHelper : UserInterfaceEventsSink
{
  public UserInterfaceEventsSink_OnResetEnvironmentsEventHandler m_OnResetEnvironmentsDelegate;
  public UserInterfaceEventsSink_OnResetCommandBarsEventHandler m_OnResetCommandBarsDelegate;
  public UserInterfaceEventsSink_OnEnvironmentChangeEventHandler m_OnEnvironmentChangeDelegate;
  public UserInterfaceEventsSink_OnResetShortcutsEventHandler m_OnResetShortcutsDelegate;
  public UserInterfaceEventsSink_OnResetRibbonInterfaceEventHandler m_OnResetRibbonInterfaceDelegate;
  public UserInterfaceEventsSink_OnResetMarkingMenuEventHandler m_OnResetMarkingMenuDelegate;
  public UserInterfaceEventsSink_OnResetInventorLayoutEventHandler m_OnResetInventorLayoutDelegate;
  public int m_dwCookie;

  public virtual void OnResetEnvironments([In] ObjectsEnumerator obj0, [In] NameValueMap obj1)
  {
    if (this.m_OnResetEnvironmentsDelegate == null)
      return;
    this.m_OnResetEnvironmentsDelegate(obj0, obj1);
  }

  public virtual void OnResetCommandBars([In] ObjectsEnumerator obj0, [In] NameValueMap obj1)
  {
    if (this.m_OnResetCommandBarsDelegate == null)
      return;
    this.m_OnResetCommandBarsDelegate(obj0, obj1);
  }

  public virtual void OnEnvironmentChange(
    [In] Environment obj0,
    [In] EnvironmentStateEnum obj1,
    [In] EventTimingEnum obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnEnvironmentChangeDelegate == null)
      return;
    this.m_OnEnvironmentChangeDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  public virtual void OnResetShortcuts([In] NameValueMap obj0)
  {
    if (this.m_OnResetShortcutsDelegate == null)
      return;
    this.m_OnResetShortcutsDelegate(obj0);
  }

  public virtual void OnResetRibbonInterface([In] NameValueMap obj0)
  {
    if (this.m_OnResetRibbonInterfaceDelegate == null)
      return;
    this.m_OnResetRibbonInterfaceDelegate(obj0);
  }

  public virtual void OnResetMarkingMenu([In] string obj0, [In] NameValueMap obj1)
  {
    if (this.m_OnResetMarkingMenuDelegate == null)
      return;
    this.m_OnResetMarkingMenuDelegate(obj0, obj1);
  }

  public virtual void OnResetInventorLayout([In] NameValueMap obj0)
  {
    if (this.m_OnResetInventorLayoutDelegate == null)
      return;
    this.m_OnResetInventorLayoutDelegate(obj0);
  }

  internal UserInterfaceEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnResetEnvironmentsDelegate = (UserInterfaceEventsSink_OnResetEnvironmentsEventHandler) null;
    this.m_OnResetCommandBarsDelegate = (UserInterfaceEventsSink_OnResetCommandBarsEventHandler) null;
    this.m_OnEnvironmentChangeDelegate = (UserInterfaceEventsSink_OnEnvironmentChangeEventHandler) null;
    this.m_OnResetShortcutsDelegate = (UserInterfaceEventsSink_OnResetShortcutsEventHandler) null;
    this.m_OnResetRibbonInterfaceDelegate = (UserInterfaceEventsSink_OnResetRibbonInterfaceEventHandler) null;
    this.m_OnResetMarkingMenuDelegate = (UserInterfaceEventsSink_OnResetMarkingMenuEventHandler) null;
    this.m_OnResetInventorLayoutDelegate = (UserInterfaceEventsSink_OnResetInventorLayoutEventHandler) null;
  }
}
