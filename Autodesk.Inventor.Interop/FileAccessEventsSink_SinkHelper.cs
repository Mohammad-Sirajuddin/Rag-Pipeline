// Decompiled with JetBrains decompiler
// Type: Inventor.FileAccessEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class FileAccessEventsSink_SinkHelper : FileAccessEventsSink
{
  public FileAccessEventsSink_OnFileResolutionEventHandler m_OnFileResolutionDelegate;
  public FileAccessEventsSink_OnFileDirtyEventHandler m_OnFileDirtyDelegate;
  public int m_dwCookie;

  public virtual void OnFileResolution(
    [In] string obj0,
    [In] string obj1,
    [In] ref byte[] obj2,
    [In] EventTimingEnum obj3,
    [In] NameValueMap obj4,
    [In] ref string obj5,
    [In] ref HandlingCodeEnum obj6)
  {
    if (this.m_OnFileResolutionDelegate == null)
      return;
    this.m_OnFileResolutionDelegate(obj0, obj1, ref obj2, obj3, obj4, out obj5, out obj6);
  }

  public virtual void OnFileDirty(
    [In] string obj0,
    [In] string obj1,
    [In] ref byte[] obj2,
    [In] string obj3,
    [In] _Document obj4,
    [In] EventTimingEnum obj5,
    [In] NameValueMap obj6,
    [In] ref HandlingCodeEnum obj7)
  {
    if (this.m_OnFileDirtyDelegate == null)
      return;
    this.m_OnFileDirtyDelegate(obj0, obj1, ref obj2, obj3, obj4, obj5, obj6, out obj7);
  }

  internal FileAccessEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnFileResolutionDelegate = (FileAccessEventsSink_OnFileResolutionEventHandler) null;
    this.m_OnFileDirtyDelegate = (FileAccessEventsSink_OnFileDirtyEventHandler) null;
  }
}
