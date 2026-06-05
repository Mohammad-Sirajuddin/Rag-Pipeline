// Decompiled with JetBrains decompiler
// Type: Inventor.PanelBarEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class PanelBarEventsSink_SinkHelper : PanelBarEventsSink
{
  public PanelBarEventsSink_OnCommandBarSelectionEventHandler m_OnCommandBarSelectionDelegate;
  public int m_dwCookie;

  public virtual void OnCommandBarSelection(
    [In] CommandBar obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnCommandBarSelectionDelegate == null)
      return;
    this.m_OnCommandBarSelectionDelegate(obj0, obj1, obj2, out obj3);
  }

  internal PanelBarEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnCommandBarSelectionDelegate = (PanelBarEventsSink_OnCommandBarSelectionEventHandler) null;
  }
}
