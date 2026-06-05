// Decompiled with JetBrains decompiler
// Type: Inventor.SearchBoxEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class SearchBoxEventsSink_SinkHelper : SearchBoxEventsSink
{
  public SearchBoxEventsSink_OnStartSearchEventHandler m_OnStartSearchDelegate;
  public SearchBoxEventsSink_OnEndSearchEventHandler m_OnEndSearchDelegate;
  public SearchBoxEventsSink_OnStopSearchEventHandler m_OnStopSearchDelegate;
  public SearchBoxEventsSink_OnClearSearchEventHandler m_OnClearSearchDelegate;
  public int m_dwCookie;

  public virtual void OnStartSearch([In] ref HandlingCodeEnum obj0)
  {
    if (this.m_OnStartSearchDelegate == null)
      return;
    this.m_OnStartSearchDelegate(out obj0);
  }

  public virtual void OnEndSearch([In] NameValueMap obj0, [In] ref HandlingCodeEnum obj1)
  {
    if (this.m_OnEndSearchDelegate == null)
      return;
    this.m_OnEndSearchDelegate(obj0, out obj1);
  }

  public virtual void OnStopSearch([In] NameValueMap obj0, [In] ref HandlingCodeEnum obj1)
  {
    if (this.m_OnStopSearchDelegate == null)
      return;
    this.m_OnStopSearchDelegate(obj0, out obj1);
  }

  public virtual void OnClearSearch([In] ref HandlingCodeEnum obj0)
  {
    if (this.m_OnClearSearchDelegate == null)
      return;
    this.m_OnClearSearchDelegate(out obj0);
  }

  internal SearchBoxEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnStartSearchDelegate = (SearchBoxEventsSink_OnStartSearchEventHandler) null;
    this.m_OnEndSearchDelegate = (SearchBoxEventsSink_OnEndSearchEventHandler) null;
    this.m_OnStopSearchDelegate = (SearchBoxEventsSink_OnStopSearchEventHandler) null;
    this.m_OnClearSearchDelegate = (SearchBoxEventsSink_OnClearSearchEventHandler) null;
  }
}
