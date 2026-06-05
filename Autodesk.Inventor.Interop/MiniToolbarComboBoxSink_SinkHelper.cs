// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarComboBoxSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class MiniToolbarComboBoxSink_SinkHelper : MiniToolbarComboBoxSink
{
  public MiniToolbarComboBoxSink_OnPreMenuDisplayEventHandler m_OnPreMenuDisplayDelegate;
  public MiniToolbarComboBoxSink_OnItemHoverEndEventHandler m_OnItemHoverEndDelegate;
  public MiniToolbarComboBoxSink_OnItemHoverStartEventHandler m_OnItemHoverStartDelegate;
  public MiniToolbarComboBoxSink_OnItemRemoveEventHandler m_OnItemRemoveDelegate;
  public MiniToolbarComboBoxSink_OnSelectEventHandler m_OnSelectDelegate;
  public int m_dwCookie;

  public virtual void OnPreMenuDisplay()
  {
    if (this.m_OnPreMenuDisplayDelegate == null)
      return;
    this.m_OnPreMenuDisplayDelegate();
  }

  public virtual void OnItemHoverEnd([In] MiniToolbarListItem obj0)
  {
    if (this.m_OnItemHoverEndDelegate == null)
      return;
    this.m_OnItemHoverEndDelegate(obj0);
  }

  public virtual void OnItemHoverStart([In] MiniToolbarListItem obj0)
  {
    if (this.m_OnItemHoverStartDelegate == null)
      return;
    this.m_OnItemHoverStartDelegate(obj0);
  }

  public virtual void OnItemRemove([In] MiniToolbarListItem obj0)
  {
    if (this.m_OnItemRemoveDelegate == null)
      return;
    this.m_OnItemRemoveDelegate(obj0);
  }

  public virtual void OnSelect([In] MiniToolbarListItem obj0)
  {
    if (this.m_OnSelectDelegate == null)
      return;
    this.m_OnSelectDelegate(obj0);
  }

  internal MiniToolbarComboBoxSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnPreMenuDisplayDelegate = (MiniToolbarComboBoxSink_OnPreMenuDisplayEventHandler) null;
    this.m_OnItemHoverEndDelegate = (MiniToolbarComboBoxSink_OnItemHoverEndEventHandler) null;
    this.m_OnItemHoverStartDelegate = (MiniToolbarComboBoxSink_OnItemHoverStartEventHandler) null;
    this.m_OnItemRemoveDelegate = (MiniToolbarComboBoxSink_OnItemRemoveEventHandler) null;
    this.m_OnSelectDelegate = (MiniToolbarComboBoxSink_OnSelectEventHandler) null;
  }
}
