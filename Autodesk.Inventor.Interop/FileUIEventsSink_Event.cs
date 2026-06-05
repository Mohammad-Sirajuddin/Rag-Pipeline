// Decompiled with JetBrains decompiler
// Type: Inventor.FileUIEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (FileUIEventsSink), typeof (FileUIEventsSink_EventProvider))]
[ComVisible(false)]
public interface FileUIEventsSink_Event
{
  event FileUIEventsSink_OnFileNewDialogEventHandler OnFileNewDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileNewDialog([In] FileUIEventsSink_OnFileNewDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileNewDialog([In] FileUIEventsSink_OnFileNewDialogEventHandler obj0);

  event FileUIEventsSink_OnFileOpenDialogEventHandler OnFileOpenDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileOpenDialog([In] FileUIEventsSink_OnFileOpenDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileOpenDialog([In] FileUIEventsSink_OnFileOpenDialogEventHandler obj0);

  event FileUIEventsSink_OnFileSaveAsDialogEventHandler OnFileSaveAsDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileSaveAsDialog(
    [In] FileUIEventsSink_OnFileSaveAsDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileSaveAsDialog(
    [In] FileUIEventsSink_OnFileSaveAsDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileInsertNewDialog(
    [In] FileUIEventsSink_OnFileInsertNewDialogEventHandler obj0);

  event FileUIEventsSink_OnFileInsertNewDialogEventHandler OnFileInsertNewDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileInsertNewDialog(
    [In] FileUIEventsSink_OnFileInsertNewDialogEventHandler obj0);

  event FileUIEventsSink_OnFileInsertDialogEventHandler OnFileInsertDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileInsertDialog(
    [In] FileUIEventsSink_OnFileInsertDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileInsertDialog(
    [In] FileUIEventsSink_OnFileInsertDialogEventHandler obj0);

  event FileUIEventsSink_OnFileOpenFromMRUEventHandler OnFileOpenFromMRU;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileOpenFromMRU(
    [In] FileUIEventsSink_OnFileOpenFromMRUEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileOpenFromMRU(
    [In] FileUIEventsSink_OnFileOpenFromMRUEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileNew([In] FileUIEventsSink_OnFileNewEventHandler obj0);

  event FileUIEventsSink_OnFileNewEventHandler OnFileNew;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileNew([In] FileUIEventsSink_OnFileNewEventHandler obj0);

  event FileUIEventsSink_OnPopulateFileMetadataEventHandler OnPopulateFileMetadata;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPopulateFileMetadata(
    [In] FileUIEventsSink_OnPopulateFileMetadataEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPopulateFileMetadata(
    [In] FileUIEventsSink_OnPopulateFileMetadataEventHandler obj0);
}
