// Decompiled with JetBrains decompiler
// Type: Inventor.TransactionEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[ComSourceInterfaces("Inventor.TransactionEventsSink\0Inventor.IRxTransactionEvents\0\0")]
[Guid("AE277675-2FDC-11D3-B78F-0060B0F159EF")]
[DefaultMember("Type")]
[ComImport]
public class TransactionEventsClass : 
  TransactionEventsObject,
  TransactionEvents,
  TransactionEventsSink_Event,
  IRxTransactionEvents_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern TransactionEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern TransactionManager Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event TransactionEventsSink_OnCommitEventHandler OnCommit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnCommit([In] TransactionEventsSink_OnCommitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnCommit([In] TransactionEventsSink_OnCommitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnUndo([In] TransactionEventsSink_OnUndoEventHandler obj0);

  public virtual extern event TransactionEventsSink_OnUndoEventHandler OnUndo;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnUndo([In] TransactionEventsSink_OnUndoEventHandler obj0);

  public virtual extern event TransactionEventsSink_OnRedoEventHandler OnRedo;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnRedo([In] TransactionEventsSink_OnRedoEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnRedo([In] TransactionEventsSink_OnRedoEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnAbort([In] TransactionEventsSink_OnAbortEventHandler obj0);

  public virtual extern event TransactionEventsSink_OnAbortEventHandler OnAbort;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnAbort([In] TransactionEventsSink_OnAbortEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDelete([In] TransactionEventsSink_OnDeleteEventHandler obj0);

  public virtual extern event TransactionEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDelete([In] TransactionEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_add_OnCommit(
    [In] IRxTransactionEvents_OnCommitEventHandler obj0);

  public virtual extern event IRxTransactionEvents_OnCommitEventHandler IRxTransactionEvents_Event_OnCommit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_remove_OnCommit(
    [In] IRxTransactionEvents_OnCommitEventHandler obj0);

  public virtual extern event IRxTransactionEvents_OnUndoEventHandler IRxTransactionEvents_Event_OnUndo;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_add_OnUndo(
    [In] IRxTransactionEvents_OnUndoEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_remove_OnUndo(
    [In] IRxTransactionEvents_OnUndoEventHandler obj0);

  public virtual extern event IRxTransactionEvents_OnRedoEventHandler IRxTransactionEvents_Event_OnRedo;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_add_OnRedo(
    [In] IRxTransactionEvents_OnRedoEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_remove_OnRedo(
    [In] IRxTransactionEvents_OnRedoEventHandler obj0);

  public virtual extern event IRxTransactionEvents_OnAbortEventHandler IRxTransactionEvents_Event_OnAbort;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_add_OnAbort(
    [In] IRxTransactionEvents_OnAbortEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_remove_OnAbort(
    [In] IRxTransactionEvents_OnAbortEventHandler obj0);

  public virtual extern event IRxTransactionEvents_OnDeleteEventHandler IRxTransactionEvents_Event_OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_add_OnDelete(
    [In] IRxTransactionEvents_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxTransactionEvents_Event_remove_OnDelete(
    [In] IRxTransactionEvents_OnDeleteEventHandler obj0);
}
