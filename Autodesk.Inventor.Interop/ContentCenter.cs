// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenter
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ContentCenter object provides the API interface to the Content Center functionality.</summary>
[Guid("8AC1686D-0646-41D5-A28F-05353181AEBA")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ContentCenter
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  Inventor.Application Parent { [DispId(2130706434 /*0x7F000002*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(50392325)]
  ContentQuery Query { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50392325), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50392326)]
  string Language { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50392326), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50392326), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50392330)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Refresh([In] bool Full = false);

  [DispId(50392327)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool ContentCenterControlled([MarshalAs(UnmanagedType.Struct), In] object Document);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50392328)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetMoniker([MarshalAs(UnmanagedType.Struct), In] object Document);

  [DispId(50392331)]
  CategoryManager CategoryManager { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50392331), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50392332)]
  FamilyManager FamilyManager { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50392332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50392333)]
  MemberManager MemberManager { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50392333), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50392334)]
  QueryManager QueryManager { [DispId(50392334), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50392337)]
  LibraryManager LibraryManager { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50392337), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50392341)]
  ContentCenterEvents ContentCenterEvents { [DispId(50392341), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50392336)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ContentCenterDialog CreateContentCenterDialog();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50392335)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object GetTableOfContents([In] GeneralDataTypeEnum ReturnAs, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50392338)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ForceRefreshCache();

  [DispId(50392339)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object GetOutOfDateParts([MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject, [In] bool Recursive = true);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50392340)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool RefreshStandardComponents(
    [MarshalAs(UnmanagedType.Interface), In] _AssemblyDocument DocumentObject,
    [In] bool Recursive = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Settings,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AssemblyRefreshInfo);

  /// <summary>Property that returns the top-most node in the Content Center tree. The entire tree can be accessed by traversing the tree beginning at this node.</summary>
  [DispId(50392342)]
  ContentTreeViewNode TreeViewTopNode { [DispId(50392342), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the specified content center object specified by the content identifier. If the object cannot be found then Nothing is returned. This can return a ContentFamily or ContentRow depending on what the identifier represents.</summary>
  /// <param name="ContentIdentifier">
  ///     <summary>Input String that was previously obtained using the ContentIdentifier property of a content center object.</summary>
  /// </param>
  /// <param name="LibraryId">
  ///     <summary>Not currently supported.</summary>
  /// </param>
  /// <returns />
  [DispId(50392343)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object GetContentObject([MarshalAs(UnmanagedType.BStr), In] string ContentIdentifier, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");
}
