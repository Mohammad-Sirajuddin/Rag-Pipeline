// Decompiled with JetBrains decompiler
// Type: Inventor.FileSaveAs
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Custom interface to access management information about a particular file version.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("9CAF98A3-33EA-11D3-B78F-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface FileSaveAs
{
  [DispId(50339334)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _WhereUsed([MarshalAs(UnmanagedType.IUnknown), In] object Document, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UNKNOWN), In, Out] ref object[] OwningDocuments);

  /// <summary>Adds a document, taken from within this tree, to the set of documents to be saved. Please note: Saving of files in Apprentice is not allowed on files that require migration (any file that has not already been migrated to the same version of the Apprentice server). The current document's NeedsMigrating property must return False before the FileSaveAs object can successfully be returned.</summary>
  /// <param name="Document">
  ///     <summary>Input object that specifies the to be saved.</summary>
  /// </param>
  /// <param name="TargetFileName">
  ///     <summary>Input String that specifies the name of the file to be saved.</summary>
  /// </param>
  /// <returns />
  [DispId(50339335)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddFileToSave([MarshalAs(UnmanagedType.IUnknown), In] object Document, [MarshalAs(UnmanagedType.BStr), In] string TargetFileName);

  /// <summary>Executes the Save As operation on each of the documents specified via the AddFileToSave method.</summary>
  /// <returns />
  [DispId(50337032)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExecuteSaveAs();

  /// <summary>Executes the Save Copy As operation on each of the documents specified via the AddFileToSave method.</summary>
  /// <returns />
  [DispId(50337033)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExecuteSaveCopyAs();

  /// <summary>Executes the Save operation on each of the documents specified via the AddFileToSave method.</summary>
  /// <returns />
  [DispId(50337034)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExecuteSave();
}
