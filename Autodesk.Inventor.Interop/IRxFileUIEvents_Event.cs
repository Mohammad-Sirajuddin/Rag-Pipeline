// Decompiled with JetBrains decompiler
// Type: Inventor.IRxFileUIEvents_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (IRxFileUIEvents), typeof (IRxFileUIEvents_EventProvider))]
public interface IRxFileUIEvents_Event
{
  event IRxFileUIEvents_OnFileNewDialogEventHandler OnFileNewDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileNewDialog([In] IRxFileUIEvents_OnFileNewDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileNewDialog([In] IRxFileUIEvents_OnFileNewDialogEventHandler obj0);

  event IRxFileUIEvents_OnFileOpenDialogEventHandler OnFileOpenDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileOpenDialog([In] IRxFileUIEvents_OnFileOpenDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileOpenDialog([In] IRxFileUIEvents_OnFileOpenDialogEventHandler obj0);

  event IRxFileUIEvents_OnFileSaveAsDialogEventHandler OnFileSaveAsDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileSaveAsDialog(
    [In] IRxFileUIEvents_OnFileSaveAsDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileSaveAsDialog(
    [In] IRxFileUIEvents_OnFileSaveAsDialogEventHandler obj0);

  event IRxFileUIEvents_OnFileInsertNewDialogEventHandler OnFileInsertNewDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileInsertNewDialog(
    [In] IRxFileUIEvents_OnFileInsertNewDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileInsertNewDialog(
    [In] IRxFileUIEvents_OnFileInsertNewDialogEventHandler obj0);

  event IRxFileUIEvents_OnFileInsertDialogEventHandler OnFileInsertDialog;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileInsertDialog(
    [In] IRxFileUIEvents_OnFileInsertDialogEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileInsertDialog(
    [In] IRxFileUIEvents_OnFileInsertDialogEventHandler obj0);
}
