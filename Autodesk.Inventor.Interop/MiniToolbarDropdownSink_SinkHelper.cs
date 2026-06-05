// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarDropdownSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class MiniToolbarDropdownSink_SinkHelper : MiniToolbarDropdownSink
{
  public MiniToolbarDropdownSink_OnPreMenuDisplayEventHandler m_OnPreMenuDisplayDelegate;
  public MiniToolbarDropdownSink_OnSelectEventHandler m_OnSelectDelegate;
  public MiniToolbarDropdownSink_OnItemRemoveEventHandler m_OnItemRemoveDelegate;
  public MiniToolbarDropdownSink_OnItemHoverEndEventHandler m_OnItemHoverEndDelegate;
  public MiniToolbarDropdownSink_OnItemHoverStartEventHandler m_OnItemHoverStartDelegate;
  public int m_dwCookie;

  public virtual void OnPreMenuDisplay()
  {
    if (this.m_OnPreMenuDisplayDelegate == null)
      return;
    this.m_OnPreMenuDisplayDelegate();
  }

  public virtual void OnSelect([In] MiniToolbarListItem obj0)
  {
    if (this.m_OnSelectDelegate == null)
      return;
    this.m_OnSelectDelegate(obj0);
  }

  public virtual void OnItemRemove([In] MiniToolbarListItem obj0)
  {
    if (this.m_OnItemRemoveDelegate == null)
      return;
    this.m_OnItemRemoveDelegate(obj0);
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

  internal MiniToolbarDropdownSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnPreMenuDisplayDelegate = (MiniToolbarDropdownSink_OnPreMenuDisplayEventHandler) null;
    this.m_OnSelectDelegate = (MiniToolbarDropdownSink_OnSelectEventHandler) null;
    this.m_OnItemRemoveDelegate = (MiniToolbarDropdownSink_OnItemRemoveEventHandler) null;
    this.m_OnItemHoverEndDelegate = (MiniToolbarDropdownSink_OnItemHoverEndEventHandler) null;
    this.m_OnItemHoverStartDelegate = (MiniToolbarDropdownSink_OnItemHoverStartEventHandler) null;
  }
}
