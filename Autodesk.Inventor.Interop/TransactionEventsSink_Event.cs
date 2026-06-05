// Decompiled with JetBrains decompiler
// Type: Inventor.TransactionEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (TransactionEventsSink), typeof (TransactionEventsSink_EventProvider))]
[ComVisible(false)]
public interface TransactionEventsSink_Event
{
  event TransactionEventsSink_OnCommitEventHandler OnCommit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCommit([In] TransactionEventsSink_OnCommitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCommit([In] TransactionEventsSink_OnCommitEventHandler obj0);

  event TransactionEventsSink_OnUndoEventHandler OnUndo;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnUndo([In] TransactionEventsSink_OnUndoEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnUndo([In] TransactionEventsSink_OnUndoEventHandler obj0);

  event TransactionEventsSink_OnRedoEventHandler OnRedo;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnRedo([In] TransactionEventsSink_OnRedoEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnRedo([In] TransactionEventsSink_OnRedoEventHandler obj0);

  event TransactionEventsSink_OnAbortEventHandler OnAbort;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnAbort([In] TransactionEventsSink_OnAbortEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnAbort([In] TransactionEventsSink_OnAbortEventHandler obj0);

  event TransactionEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDelete([In] TransactionEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDelete([In] TransactionEventsSink_OnDeleteEventHandler obj0);
}
