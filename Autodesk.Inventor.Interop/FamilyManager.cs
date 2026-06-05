// Decompiled with JetBrains decompiler
// Type: Inventor.FamilyManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>FamilyManager Object.</summary>
[Guid("BFB40FAA-DEC6-4C84-BBA2-8FD424F3C564")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface FamilyManager
{
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(50410241)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFamily([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410242)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string PublishFamily([MarshalAs(UnmanagedType.BStr), In] string FamilyXml, [MarshalAs(UnmanagedType.BStr), In] string LibraryId);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410243)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteFamily([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410245)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string CopyFamily([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string FromLibraryId, [MarshalAs(UnmanagedType.BStr), In] string ToLibraryId, [In] bool Associative = true);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410246)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UpdateFamily([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410247)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFamilyProperties([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [DispId(50410248)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditFamilyProperties([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string FamilyProps);

  [DispId(50410249)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFamilyTemplates(
    [MarshalAs(UnmanagedType.BStr), In] string FamilyId,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "",
    [MarshalAs(UnmanagedType.BStr), In] string TemplateName = "",
    [In] bool NoTemplateFile = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410250)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditFamilyTemplate([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string FamilyTemplate);

  [DispId(50410251)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteFamilyTemplate([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string FamilyTemplate);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410252)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFamilyTable([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "", [In] bool FullyPopulated = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410265)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetEvaluatedRows(
    [MarshalAs(UnmanagedType.BStr), In] string FamilyId,
    [MarshalAs(UnmanagedType.Struct), In] object RowIds,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] ColumnsIds,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [DispId(50410272)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetEvaluatedColumns(
    [MarshalAs(UnmanagedType.BStr), In] string FamilyId,
    [MarshalAs(UnmanagedType.Struct), In] object ColumnIds,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] RowIds,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410253)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditFamilyTable([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string FamilyTable);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410254)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFamilyParameterMap([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "");

  [DispId(50410255)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditFamilyParameterMap([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string FamilyParameterMap);

  [DispId(50410256)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFamilyStrings(
    [MarshalAs(UnmanagedType.BStr), In] string FamilyId,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "",
    [MarshalAs(UnmanagedType.BStr), In] string Language = "",
    [In] bool EnumerationOnly = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditFamilyStrings([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string FamilyStrings);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
  string[] GetFamilyThumbnails([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] FamilyIds, [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "", [In] bool CachedOnly = false);

  [DispId(50410259)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditFamilyThumbnail([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string ThumbnailFile);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410260)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetItem([MarshalAs(UnmanagedType.BStr), In] string FamilyId);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410261)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetTableFromExcel([MarshalAs(UnmanagedType.BStr), In] string ExcelFile, [MarshalAs(UnmanagedType.BStr), In] string WorkSheet = "");

  [DispId(50410262)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExcelFromTable([MarshalAs(UnmanagedType.BStr), In] string Table, [MarshalAs(UnmanagedType.BStr), In] string ExcelFile, [MarshalAs(UnmanagedType.BStr), In] string WorkSheet);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410263)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetTableFromiPart([MarshalAs(UnmanagedType.BStr), In] string iPartFile);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410264)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EditFamily([MarshalAs(UnmanagedType.BStr), In] string FamilyId, [MarshalAs(UnmanagedType.BStr), In] string LibraryId, [MarshalAs(UnmanagedType.BStr), In] string FamilyXml);

  [DispId(50410273)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetFamilyTable2(
    [MarshalAs(UnmanagedType.BStr), In] string FamilyId,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "",
    [In] bool FullyPopulated = false,
    [In] ContentCenterDecimalMarkerOptionEnum decimalMarker = ContentCenterDecimalMarkerOptionEnum.kCCDecimalMarkerOptionDefault);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50410274)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  NameValueMap GetEvaluatedRow(
    [MarshalAs(UnmanagedType.BStr), In] string FamilyId,
    [MarshalAs(UnmanagedType.BStr), In] string RowId,
    [MarshalAs(UnmanagedType.BStr), In] string LibraryId = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ColumnIds,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ParameterValueOverrides,
    [In] ContentCenterDecimalMarkerOptionEnum decimalMarker = ContentCenterDecimalMarkerOptionEnum.kCCDecimalMarkerOptionDefault);
}
