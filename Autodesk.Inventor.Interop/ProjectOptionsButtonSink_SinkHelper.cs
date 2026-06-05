// Decompiled with JetBrains decompiler
// Type: Inventor.ProjectOptionsButtonSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class ProjectOptionsButtonSink_SinkHelper : ProjectOptionsButtonSink
{
  public ProjectOptionsButtonSink_OnClickEventHandler m_OnClickDelegate;
  public int m_dwCookie;

  public virtual void OnClick([In] NameValueMap obj0)
  {
    if (this.m_OnClickDelegate == null)
      return;
    this.m_OnClickDelegate(obj0);
  }

  internal ProjectOptionsButtonSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnClickDelegate = (ProjectOptionsButtonSink_OnClickEventHandler) null;
  }
}
