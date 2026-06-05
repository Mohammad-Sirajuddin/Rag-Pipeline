// Decompiled with JetBrains decompiler
// Type: Inventor.FileManagerEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class FileManagerEventsSink_SinkHelper : FileManagerEventsSink
{
  public FileManagerEventsSink_OnFileDeleteEventHandler m_OnFileDeleteDelegate;
  public FileManagerEventsSink_OnFileCopyEventHandler m_OnFileCopyDelegate;
  public int m_dwCookie;

  public virtual void OnFileDelete([In] string obj0, [In] NameValueMap obj1, [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnFileDeleteDelegate == null)
      return;
    this.m_OnFileDeleteDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnFileCopy(
    [In] string obj0,
    [In] string obj1,
    [In] bool obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnFileCopyDelegate == null)
      return;
    this.m_OnFileCopyDelegate(obj0, obj1, obj2, obj3, out obj4);
  }

  internal FileManagerEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnFileDeleteDelegate = (FileManagerEventsSink_OnFileDeleteEventHandler) null;
    this.m_OnFileCopyDelegate = (FileManagerEventsSink_OnFileCopyEventHandler) null;
  }
}
