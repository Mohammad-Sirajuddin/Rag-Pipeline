// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class ContentCenterEventsSink_SinkHelper : ContentCenterEventsSink
{
  public ContentCenterEventsSink_OnRefreshStandardComponentsEventHandler m_OnRefreshStandardComponentsDelegate;
  public int m_dwCookie;

  public virtual void OnRefreshStandardComponents(
    [In] _Document obj0,
    [In] EventTimingEnum obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnRefreshStandardComponentsDelegate == null)
      return;
    this.m_OnRefreshStandardComponentsDelegate(obj0, obj1, obj2, out obj3);
  }

  internal ContentCenterEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnRefreshStandardComponentsDelegate = (ContentCenterEventsSink_OnRefreshStandardComponentsEventHandler) null;
  }
}
