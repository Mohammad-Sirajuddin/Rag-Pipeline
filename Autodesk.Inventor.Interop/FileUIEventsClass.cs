// Decompiled with JetBrains decompiler
// Type: Inventor.FileUIEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("70109AAA-63C1-11D2-B78B-0060B0EC020B")]
[ClassInterface(ClassInterfaceType.None)]
[ComSourceInterfaces("Inventor.FileUIEventsSink\0Inventor.IRxFileUIEvents\0\0")]
[DefaultMember("Type")]
[ComImport]
public class FileUIEventsClass : 
  FileUIEventsObject,
  FileUIEvents,
  FileUIEventsSink_Event,
  IRxFileUIEvents_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern FileUIEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern Application Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50333959 /*0x03000907*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void PopulateFileMetadata(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection FileMetadataObjects,
    [MarshalAs(UnmanagedType.BStr), In] string Formulae,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    out HandlingCodeEnum HandlingCode);

  public virtual extern event FileUIEventsSink_OnFileNewDialogEventHandler OnFileNewDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnFileNewDialog([In] FileUIEventsSink_OnFileNewDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnFileNewDialog(
    [In] FileUIEventsSink_OnFileNewDialogEventHandler obj0);

  public virtual extern event FileUIEventsSink_OnFileOpenDialogEventHandler OnFileOpenDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnFileOpenDialog([In] FileUIEventsSink_OnFileOpenDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnFileOpenDialog(
    [In] FileUIEventsSink_OnFileOpenDialogEventHandler obj0);

  public virtual extern event FileUIEventsSink_OnFileSaveAsDialogEventHandler OnFileSaveAsDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnFileSaveAsDialog(
    [In] FileUIEventsSink_OnFileSaveAsDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnFileSaveAsDialog(
    [In] FileUIEventsSink_OnFileSaveAsDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnFileInsertNewDialog(
    [In] FileUIEventsSink_OnFileInsertNewDialogEventHandler obj0);

  public virtual extern event FileUIEventsSink_OnFileInsertNewDialogEventHandler OnFileInsertNewDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnFileInsertNewDialog(
    [In] FileUIEventsSink_OnFileInsertNewDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnFileInsertDialog(
    [In] FileUIEventsSink_OnFileInsertDialogEventHandler obj0);

  public virtual extern event FileUIEventsSink_OnFileInsertDialogEventHandler OnFileInsertDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnFileInsertDialog(
    [In] FileUIEventsSink_OnFileInsertDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnFileOpenFromMRU(
    [In] FileUIEventsSink_OnFileOpenFromMRUEventHandler obj0);

  public virtual extern event FileUIEventsSink_OnFileOpenFromMRUEventHandler OnFileOpenFromMRU;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnFileOpenFromMRU(
    [In] FileUIEventsSink_OnFileOpenFromMRUEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnFileNew([In] FileUIEventsSink_OnFileNewEventHandler obj0);

  public virtual extern event FileUIEventsSink_OnFileNewEventHandler OnFileNew;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnFileNew([In] FileUIEventsSink_OnFileNewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnPopulateFileMetadata(
    [In] FileUIEventsSink_OnPopulateFileMetadataEventHandler obj0);

  public virtual extern event FileUIEventsSink_OnPopulateFileMetadataEventHandler OnPopulateFileMetadata;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnPopulateFileMetadata(
    [In] FileUIEventsSink_OnPopulateFileMetadataEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_add_OnFileNewDialog(
    [In] IRxFileUIEvents_OnFileNewDialogEventHandler obj0);

  public virtual extern event IRxFileUIEvents_OnFileNewDialogEventHandler IRxFileUIEvents_Event_OnFileNewDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_remove_OnFileNewDialog(
    [In] IRxFileUIEvents_OnFileNewDialogEventHandler obj0);

  public virtual extern event IRxFileUIEvents_OnFileOpenDialogEventHandler IRxFileUIEvents_Event_OnFileOpenDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_add_OnFileOpenDialog(
    [In] IRxFileUIEvents_OnFileOpenDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_remove_OnFileOpenDialog(
    [In] IRxFileUIEvents_OnFileOpenDialogEventHandler obj0);

  public virtual extern event IRxFileUIEvents_OnFileSaveAsDialogEventHandler IRxFileUIEvents_Event_OnFileSaveAsDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_add_OnFileSaveAsDialog(
    [In] IRxFileUIEvents_OnFileSaveAsDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_remove_OnFileSaveAsDialog(
    [In] IRxFileUIEvents_OnFileSaveAsDialogEventHandler obj0);

  public virtual extern event IRxFileUIEvents_OnFileInsertNewDialogEventHandler IRxFileUIEvents_Event_OnFileInsertNewDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_add_OnFileInsertNewDialog(
    [In] IRxFileUIEvents_OnFileInsertNewDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_remove_OnFileInsertNewDialog(
    [In] IRxFileUIEvents_OnFileInsertNewDialogEventHandler obj0);

  public virtual extern event IRxFileUIEvents_OnFileInsertDialogEventHandler IRxFileUIEvents_Event_OnFileInsertDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_add_OnFileInsertDialog(
    [In] IRxFileUIEvents_OnFileInsertDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxFileUIEvents_Event_remove_OnFileInsertDialog(
    [In] IRxFileUIEvents_OnFileInsertDialogEventHandler obj0);
}
