// Decompiled with JetBrains decompiler
// Type: Inventor.IRxTransactionEvents_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (IRxTransactionEvents), typeof (IRxTransactionEvents_EventProvider))]
[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface IRxTransactionEvents_Event
{
  event IRxTransactionEvents_OnCommitEventHandler OnCommit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCommit([In] IRxTransactionEvents_OnCommitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCommit([In] IRxTransactionEvents_OnCommitEventHandler obj0);

  event IRxTransactionEvents_OnUndoEventHandler OnUndo;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnUndo([In] IRxTransactionEvents_OnUndoEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnUndo([In] IRxTransactionEvents_OnUndoEventHandler obj0);

  event IRxTransactionEvents_OnRedoEventHandler OnRedo;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnRedo([In] IRxTransactionEvents_OnRedoEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnRedo([In] IRxTransactionEvents_OnRedoEventHandler obj0);

  event IRxTransactionEvents_OnAbortEventHandler OnAbort;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnAbort([In] IRxTransactionEvents_OnAbortEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnAbort([In] IRxTransactionEvents_OnAbortEventHandler obj0);

  event IRxTransactionEvents_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDelete([In] IRxTransactionEvents_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDelete([In] IRxTransactionEvents_OnDeleteEventHandler obj0);
}
