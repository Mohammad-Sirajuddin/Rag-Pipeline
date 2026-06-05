// Decompiled with JetBrains decompiler
// Type: Inventor.MemberManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>MemberManager Object.</summary>
[Guid("2B24FE45-C9E2-4590-BA7E-F7DB0E5A683F")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface MemberManager
{
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410497)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetMemberValues([MarshalAs(UnmanagedType.BStr), In] string Moniker, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410498)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object EvaluateTableExpression(
    [MarshalAs(UnmanagedType.BStr), In] string Expression,
    [In] GeneralDataTypeEnum ValueType,
    [MarshalAs(UnmanagedType.BStr), In] string DefaultUnitType,
    [In] bool AsValue,
    [MarshalAs(UnmanagedType.BStr), In] string Moniker,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomParameters);

  [DispId(50410499)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetInstance(
    [MarshalAs(UnmanagedType.BStr), In] string Moniker,
    out ContentCenterInstanceStatusEnum InstanceStatus,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomParameters,
    [MarshalAs(UnmanagedType.BStr), In] string FullFileName = "");

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410512)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetRefreshedInstance(
    [MarshalAs(UnmanagedType.BStr), In] string Moniker,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomParameters,
    [MarshalAs(UnmanagedType.BStr), In] string FullFileName = "");

  [DispId(50410509)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetLastError(out MemberManagerErrorsEnum Error);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410500)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  _Document GetNewInstance([MarshalAs(UnmanagedType.BStr), In] string Moniker, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "", [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomParameters);

  [DispId(50410501)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetBatchEditParameters([MarshalAs(UnmanagedType.BStr), In] string Moniker, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "", [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomParameters);

  [DispId(50410502)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  LinkStatusEnum get_InstanceStatus([MarshalAs(UnmanagedType.BStr), In] string Moniker, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [DispId(50410503)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetItem([MarshalAs(UnmanagedType.BStr), In] string Moniker);

  [DispId(50410504)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetMoniker([MarshalAs(UnmanagedType.BStr), In] string RowId, [MarshalAs(UnmanagedType.BStr), In] string Family);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410505)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFamilyFromMoniker([MarshalAs(UnmanagedType.BStr), In] string Moniker);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410506)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetRowIdFromMoniker([MarshalAs(UnmanagedType.BStr), In] string Moniker);

  [DispId(50410507)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetMemberCategorization(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Categories,
    [MarshalAs(UnmanagedType.BStr), In] string FamilyParamMap,
    [MarshalAs(UnmanagedType.BStr), In] string Table,
    [MarshalAs(UnmanagedType.BStr), In] string TemplateParams);

  [DispId(50410508)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetDefaultTableWithMap(
    [MarshalAs(UnmanagedType.BStr), In] string MemberCategorization,
    [MarshalAs(UnmanagedType.BStr), In] string TemplateFile,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Categories,
    [MarshalAs(UnmanagedType.BStr)] out string DefaultTable,
    [MarshalAs(UnmanagedType.BStr)] out string FamilyParamMap,
    [MarshalAs(UnmanagedType.BStr)] out string TemplateParams);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410525)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  NameValueMap GetUserParametersFromInstance([MarshalAs(UnmanagedType.Struct), In] object Instance);
}
