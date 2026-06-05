// Decompiled with JetBrains decompiler
// Type: Inventor.CategoryManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>CategoryManager Object.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("2B4C4468-F71B-44EE-BAC6-C68CD4F8DDA1")]
[ComImport]
public interface CategoryManager
{
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50409985)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetCategory([MarshalAs(UnmanagedType.BStr), In] string CategoryId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [DispId(50409986)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string AddCategory([MarshalAs(UnmanagedType.BStr), In] string ParentCategory, [MarshalAs(UnmanagedType.BStr), In] string NewCategoryXml, [MarshalAs(UnmanagedType.BStr), In] string LibraryId);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50409987)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditCategory([MarshalAs(UnmanagedType.BStr), In] string CategoryXml, [MarshalAs(UnmanagedType.BStr), In] string LibraryId);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50409988)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteCategory([MarshalAs(UnmanagedType.BStr), In] string CategoryId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50409989)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetCategoryStrings(
    [MarshalAs(UnmanagedType.BStr), In] string CategoryId,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "",
    [MarshalAs(UnmanagedType.BStr), In] string Language = "",
    [In] bool EnumerationOnly = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50409990)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditCategoryStrings([MarshalAs(UnmanagedType.BStr), In] string CategoryId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string CategoryStrings);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50409991)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetCategoryIcons([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] CategoryIds, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50409992)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditCategoryIcon([MarshalAs(UnmanagedType.BStr), In] string CategoryId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string IconFile);

  [DispId(50409993)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetItem([MarshalAs(UnmanagedType.BStr), In] string CategoryId);
}
