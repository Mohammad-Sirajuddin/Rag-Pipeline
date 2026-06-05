// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterDialogEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComSourceInterfaces("Inventor.ContentCenterDialogEventsSink\0\0")]
[Guid("87359527-E87E-456C-BDD3-F82FACBABAD2")]
[ComImport]
public class ContentCenterDialogEventsClass : 
  ContentCenterDialogEventsObject,
  ContentCenterDialogEvents,
  ContentCenterDialogEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern ContentCenterDialogEventsClass();

  [DispId(2130706435 /*0x7F000003*/)]
  public virtual extern ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event ContentCenterDialogEventsSink_OnSelectEventHandler OnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnSelect(
    [In] ContentCenterDialogEventsSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnSelect(
    [In] ContentCenterDialogEventsSink_OnSelectEventHandler obj0);

  public virtual extern event ContentCenterDialogEventsSink_OnSelectionCommitEventHandler OnSelectionCommit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnSelectionCommit(
    [In] ContentCenterDialogEventsSink_OnSelectionCommitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnSelectionCommit(
    [In] ContentCenterDialogEventsSink_OnSelectionCommitEventHandler obj0);

  public virtual extern event ContentCenterDialogEventsSink_OnTerminateEventHandler OnTerminate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnTerminate(
    [In] ContentCenterDialogEventsSink_OnTerminateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnTerminate(
    [In] ContentCenterDialogEventsSink_OnTerminateEventHandler obj0);
}
