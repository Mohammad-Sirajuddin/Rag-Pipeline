// Decompiled with JetBrains decompiler
// Type: Inventor.TransactionManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The TransactionManager object encapsulates all of the transaction-based functionality. See the article in the overviews section.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[Guid("AE277672-2FDC-11D3-B78F-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface TransactionManager
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the collection of all committed transactions currently held by the system. These can be undone in reverse sequence.</summary>
  [DispId(50341377)]
  TransactionsEnumerator CommittedTransactions { [DispId(50341377), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection of all currently undone transactions. These can be redone in forward sequence.</summary>
  [DispId(50341378)]
  TransactionsEnumerator UndoneTransactions { [DispId(50341378), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the current transaction in progress.</summary>
  [DispId(50341385)]
  Transaction CurrentTransaction { [DispId(50341385), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object that will fire transaction events.</summary>
  [DispId(50341379)]
  TransactionEvents TransactionEvents { [DispId(50341379), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50341380)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Transaction StartTransaction([MarshalAs(UnmanagedType.Interface), In] _Document Document, [MarshalAs(UnmanagedType.BStr), In] string DisplayName);

  [DispId(50341389)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Transaction StartGlobalTransaction([MarshalAs(UnmanagedType.Interface), In] _Document Document, [MarshalAs(UnmanagedType.BStr), In] string DisplayName);

  /// <summary>Sets a bookmark in the current transaction in progress.</summary>
  /// <returns />
  [DispId(50341386)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CheckPoint SetCheckPoint();

  /// <summary>Undoes the current transaction.</summary>
  /// <returns />
  [DispId(50341382)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UndoTransaction();

  /// <summary>Aborts back up to the checkpoint specified.</summary>
  /// <param name="CheckPoint">
  ///     <summary>Input CheckPoint that specifies the checkpoint to abort back to.</summary>
  /// </param>
  /// <returns />
  [DispId(50341387)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GoToCheckPoint([MarshalAs(UnmanagedType.Interface), In] CheckPoint CheckPoint);

  /// <summary>Redoes the transaction following the current (if that had been undone).</summary>
  /// <returns />
  [DispId(50341383)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RedoTransaction();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50341388)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Transaction _StartUnidentifiedTransaction();

  /// <summary>Start a transaction that wraps a document open or new document operation.</summary>
  /// <param name="DisplayName">
  ///     <summary>The display name of this transaction.</summary>
  /// </param>
  /// <returns />
  [DispId(50341390)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Transaction StartTransactionForDocumentOpen([MarshalAs(UnmanagedType.BStr), In] string DisplayName);

  /// <summary>Method that clears all the transactions in the committed and undone stacks. After this method is called a user may no longer Undo/Redo until another transaction is committed. This method fails if an identified transaction is in progress.</summary>
  /// <returns />
  [DispId(50341391)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearAllTransactions();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50341392)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Transaction StartTransactionWithOptions(
    [MarshalAs(UnmanagedType.Interface), In] _Document Document,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50341381)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Transaction EndTransaction();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50341384)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AbortTransaction([In] TransactionPointEnum TransactionPoint, [MarshalAs(UnmanagedType.Struct), In, Optional] object TransactionObject);
}
