// Decompiled with JetBrains decompiler
// Type: Inventor.ContentQuerySink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class ContentQuerySink_SinkHelper : ContentQuerySink
{
  public ContentQuerySink_OnCancelEventHandler m_OnCancelDelegate;
  public ContentQuerySink_OnDoneEventHandler m_OnDoneDelegate;
  public int m_dwCookie;

  public virtual void OnCancel()
  {
    if (this.m_OnCancelDelegate == null)
      return;
    this.m_OnCancelDelegate();
  }

  public virtual void OnDone([In] string obj0)
  {
    if (this.m_OnDoneDelegate == null)
      return;
    this.m_OnDoneDelegate(obj0);
  }

  internal ContentQuerySink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnCancelDelegate = (ContentQuerySink_OnCancelEventHandler) null;
    this.m_OnDoneDelegate = (ContentQuerySink_OnDoneEventHandler) null;
  }
}
