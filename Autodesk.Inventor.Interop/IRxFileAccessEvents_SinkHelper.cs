// Decompiled with JetBrains decompiler
// Type: Inventor.IRxFileAccessEvents_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class IRxFileAccessEvents_SinkHelper : IRxFileAccessEvents
{
  public IRxFileAccessEvents_OnFileResolutionEventHandler m_OnFileResolutionDelegate;
  public IRxFileAccessEvents_OnFileDirtyEventHandler m_OnFileDirtyDelegate;
  public int m_dwCookie;

  public virtual void OnFileResolution(
    [In] string obj0,
    [In] string obj1,
    [In] ref byte[] obj2,
    [In] ref string obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnFileResolutionDelegate == null)
      return;
    this.m_OnFileResolutionDelegate(obj0, obj1, ref obj2, out obj3, out obj4);
  }

  public virtual void OnFileDirty(
    [In] string obj0,
    [In] string obj1,
    [In] ref byte[] obj2,
    [In] string obj3,
    [In] _Document obj4,
    [In] ref HandlingCodeEnum obj5)
  {
    if (this.m_OnFileDirtyDelegate == null)
      return;
    this.m_OnFileDirtyDelegate(obj0, obj1, ref obj2, obj3, obj4, out obj5);
  }

  internal IRxFileAccessEvents_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnFileResolutionDelegate = (IRxFileAccessEvents_OnFileResolutionEventHandler) null;
    this.m_OnFileDirtyDelegate = (IRxFileAccessEvents_OnFileDirtyEventHandler) null;
  }
}
