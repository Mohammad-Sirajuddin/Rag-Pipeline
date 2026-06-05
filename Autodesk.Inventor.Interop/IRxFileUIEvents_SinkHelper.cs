// Decompiled with JetBrains decompiler
// Type: Inventor.IRxFileUIEvents_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class IRxFileUIEvents_SinkHelper : IRxFileUIEvents
{
  public IRxFileUIEvents_OnFileNewDialogEventHandler m_OnFileNewDialogDelegate;
  public IRxFileUIEvents_OnFileOpenDialogEventHandler m_OnFileOpenDialogDelegate;
  public IRxFileUIEvents_OnFileSaveAsDialogEventHandler m_OnFileSaveAsDialogDelegate;
  public IRxFileUIEvents_OnFileInsertNewDialogEventHandler m_OnFileInsertNewDialogDelegate;
  public IRxFileUIEvents_OnFileInsertDialogEventHandler m_OnFileInsertDialogDelegate;
  public int m_dwCookie;

  public virtual void OnFileNewDialog(
    [In] string obj0,
    [In] int obj1,
    [In] ref string obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnFileNewDialogDelegate == null)
      return;
    this.m_OnFileNewDialogDelegate(obj0, obj1, out obj2, out obj3);
  }

  public virtual void OnFileOpenDialog(
    [In] ref string[] obj0,
    [In] int obj1,
    [In] ref string obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnFileOpenDialogDelegate == null)
      return;
    this.m_OnFileOpenDialogDelegate(ref obj0, obj1, out obj2, out obj3);
  }

  public virtual void OnFileSaveAsDialog(
    [In] ref string[] obj0,
    [In] bool obj1,
    [In] int obj2,
    [In] ref string obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnFileSaveAsDialogDelegate == null)
      return;
    this.m_OnFileSaveAsDialogDelegate(ref obj0, obj1, obj2, out obj3, out obj4);
  }

  public virtual void OnFileInsertNewDialog(
    [In] string obj0,
    [In] ref string[] obj1,
    [In] _Document obj2,
    [In] int obj3,
    [In] ref string obj4,
    [In] ref string obj5,
    [In] ref string obj6,
    [In] ref string obj7,
    [In] ref byte[] obj8,
    [In] ref HandlingCodeEnum obj9)
  {
    if (this.m_OnFileInsertNewDialogDelegate == null)
      return;
    this.m_OnFileInsertNewDialogDelegate(obj0, ref obj1, obj2, obj3, out obj4, out obj5, out obj6, out obj7, out obj8, out obj9);
  }

  public virtual void OnFileInsertDialog(
    [In] ref string[] obj0,
    [In] _Document obj1,
    [In] int obj2,
    [In] ref string obj3,
    [In] ref string obj4,
    [In] ref string obj5,
    [In] ref byte[] obj6,
    [In] ref HandlingCodeEnum obj7)
  {
    if (this.m_OnFileInsertDialogDelegate == null)
      return;
    this.m_OnFileInsertDialogDelegate(ref obj0, obj1, obj2, out obj3, out obj4, out obj5, out obj6, out obj7);
  }

  internal IRxFileUIEvents_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnFileNewDialogDelegate = (IRxFileUIEvents_OnFileNewDialogEventHandler) null;
    this.m_OnFileOpenDialogDelegate = (IRxFileUIEvents_OnFileOpenDialogEventHandler) null;
    this.m_OnFileSaveAsDialogDelegate = (IRxFileUIEvents_OnFileSaveAsDialogEventHandler) null;
    this.m_OnFileInsertNewDialogDelegate = (IRxFileUIEvents_OnFileInsertNewDialogEventHandler) null;
    this.m_OnFileInsertDialogDelegate = (IRxFileUIEvents_OnFileInsertDialogEventHandler) null;
  }
}
