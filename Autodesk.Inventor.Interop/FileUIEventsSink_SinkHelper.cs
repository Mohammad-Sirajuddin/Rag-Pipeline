// Decompiled with JetBrains decompiler
// Type: Inventor.FileUIEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public sealed class FileUIEventsSink_SinkHelper : FileUIEventsSink
{
  public FileUIEventsSink_OnFileNewDialogEventHandler m_OnFileNewDialogDelegate;
  public FileUIEventsSink_OnFileOpenDialogEventHandler m_OnFileOpenDialogDelegate;
  public FileUIEventsSink_OnFileSaveAsDialogEventHandler m_OnFileSaveAsDialogDelegate;
  public FileUIEventsSink_OnFileInsertNewDialogEventHandler m_OnFileInsertNewDialogDelegate;
  public FileUIEventsSink_OnFileInsertDialogEventHandler m_OnFileInsertDialogDelegate;
  public FileUIEventsSink_OnFileOpenFromMRUEventHandler m_OnFileOpenFromMRUDelegate;
  public FileUIEventsSink_OnFileNewEventHandler m_OnFileNewDelegate;
  public FileUIEventsSink_OnPopulateFileMetadataEventHandler m_OnPopulateFileMetadataDelegate;
  public int m_dwCookie;

  public virtual void OnFileNewDialog(
    [In] string obj0,
    [In] int obj1,
    [In] ref string obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnFileNewDialogDelegate == null)
      return;
    this.m_OnFileNewDialogDelegate(obj0, obj1, out obj2, obj3, out obj4);
  }

  public virtual void OnFileOpenDialog(
    [In] ref string[] obj0,
    [In] int obj1,
    [In] ref string obj2,
    [In] NameValueMap obj3,
    [In] ref HandlingCodeEnum obj4)
  {
    if (this.m_OnFileOpenDialogDelegate == null)
      return;
    this.m_OnFileOpenDialogDelegate(ref obj0, obj1, out obj2, obj3, out obj4);
  }

  public virtual void OnFileSaveAsDialog(
    [In] ref string[] obj0,
    [In] bool obj1,
    [In] int obj2,
    [In] ref string obj3,
    [In] NameValueMap obj4,
    [In] ref HandlingCodeEnum obj5)
  {
    if (this.m_OnFileSaveAsDialogDelegate == null)
      return;
    this.m_OnFileSaveAsDialogDelegate(ref obj0, obj1, obj2, out obj3, obj4, out obj5);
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
    [In] NameValueMap obj9,
    [In] ref HandlingCodeEnum obj10)
  {
    if (this.m_OnFileInsertNewDialogDelegate == null)
      return;
    this.m_OnFileInsertNewDialogDelegate(obj0, ref obj1, obj2, obj3, out obj4, out obj5, out obj6, out obj7, ref obj8, obj9, out obj10);
  }

  public virtual void OnFileInsertDialog(
    [In] ref string[] obj0,
    [In] _Document obj1,
    [In] int obj2,
    [In] ref string obj3,
    [In] ref string obj4,
    [In] ref string obj5,
    [In] ref byte[] obj6,
    [In] NameValueMap obj7,
    [In] ref HandlingCodeEnum obj8)
  {
    if (this.m_OnFileInsertDialogDelegate == null)
      return;
    this.m_OnFileInsertDialogDelegate(ref obj0, obj1, obj2, out obj3, out obj4, out obj5, ref obj6, obj7, out obj8);
  }

  public virtual void OnFileOpenFromMRU(
    [In] ref string obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnFileOpenFromMRUDelegate == null)
      return;
    this.m_OnFileOpenFromMRUDelegate(ref obj0, obj1, out obj2);
  }

  public virtual void OnFileNew(
    [In] DocumentTypeEnum obj0,
    [In] ref string obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnFileNewDelegate == null)
      return;
    this.m_OnFileNewDelegate(obj0, ref obj1, obj2, out obj3);
  }

  public virtual void OnPopulateFileMetadata(
    [In] ObjectsEnumerator obj0,
    [In] string obj1,
    [In] NameValueMap obj2,
    [In] ref HandlingCodeEnum obj3)
  {
    if (this.m_OnPopulateFileMetadataDelegate == null)
      return;
    this.m_OnPopulateFileMetadataDelegate(obj0, obj1, obj2, out obj3);
  }

  internal FileUIEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnFileNewDialogDelegate = (FileUIEventsSink_OnFileNewDialogEventHandler) null;
    this.m_OnFileOpenDialogDelegate = (FileUIEventsSink_OnFileOpenDialogEventHandler) null;
    this.m_OnFileSaveAsDialogDelegate = (FileUIEventsSink_OnFileSaveAsDialogEventHandler) null;
    this.m_OnFileInsertNewDialogDelegate = (FileUIEventsSink_OnFileInsertNewDialogEventHandler) null;
    this.m_OnFileInsertDialogDelegate = (FileUIEventsSink_OnFileInsertDialogEventHandler) null;
    this.m_OnFileOpenFromMRUDelegate = (FileUIEventsSink_OnFileOpenFromMRUEventHandler) null;
    this.m_OnFileNewDelegate = (FileUIEventsSink_OnFileNewEventHandler) null;
    this.m_OnPopulateFileMetadataDelegate = (FileUIEventsSink_OnPopulateFileMetadataEventHandler) null;
  }
}
