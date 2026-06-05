// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterDialogEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[ComEventInterface(typeof (ContentCenterDialogEventsSink), typeof (ContentCenterDialogEventsSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface ContentCenterDialogEventsSink_Event
{
  event ContentCenterDialogEventsSink_OnSelectEventHandler OnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSelect(
    [In] ContentCenterDialogEventsSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSelect(
    [In] ContentCenterDialogEventsSink_OnSelectEventHandler obj0);

  event ContentCenterDialogEventsSink_OnSelectionCommitEventHandler OnSelectionCommit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSelectionCommit(
    [In] ContentCenterDialogEventsSink_OnSelectionCommitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSelectionCommit(
    [In] ContentCenterDialogEventsSink_OnSelectionCommitEventHandler obj0);

  event ContentCenterDialogEventsSink_OnTerminateEventHandler OnTerminate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnTerminate(
    [In] ContentCenterDialogEventsSink_OnTerminateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnTerminate(
    [In] ContentCenterDialogEventsSink_OnTerminateEventHandler obj0);
}
