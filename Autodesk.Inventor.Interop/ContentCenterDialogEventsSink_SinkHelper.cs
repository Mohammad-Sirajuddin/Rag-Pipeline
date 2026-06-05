// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterDialogEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class ContentCenterDialogEventsSink_SinkHelper : ContentCenterDialogEventsSink
{
  public ContentCenterDialogEventsSink_OnSelectEventHandler m_OnSelectDelegate;
  public ContentCenterDialogEventsSink_OnSelectionCommitEventHandler m_OnSelectionCommitDelegate;
  public ContentCenterDialogEventsSink_OnTerminateEventHandler m_OnTerminateDelegate;
  public int m_dwCookie;

  public virtual void OnSelect([In] NameValueMap obj0, [In] NameValueMap obj1, [In] ref string obj2)
  {
    if (this.m_OnSelectDelegate == null)
      return;
    this.m_OnSelectDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnSelectionCommit([In] NameValueMap obj0, [In] NameValueMap obj1, [In] ref string obj2)
  {
    if (this.m_OnSelectionCommitDelegate == null)
      return;
    this.m_OnSelectionCommitDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnTerminate([In] bool obj0, [In] NameValueMap obj1)
  {
    if (this.m_OnTerminateDelegate == null)
      return;
    this.m_OnTerminateDelegate(obj0, obj1);
  }

  internal ContentCenterDialogEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnSelectDelegate = (ContentCenterDialogEventsSink_OnSelectEventHandler) null;
    this.m_OnSelectionCommitDelegate = (ContentCenterDialogEventsSink_OnSelectionCommitEventHandler) null;
    this.m_OnTerminateDelegate = (ContentCenterDialogEventsSink_OnTerminateEventHandler) null;
  }
}
