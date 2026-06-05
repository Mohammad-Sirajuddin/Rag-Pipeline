// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingHatchPatternsManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>DrawingHatchPatternsManager Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("B3B28D8B-FD4E-4462-A80F-A9E67A72920E")]
[ComImport]
public interface DrawingHatchPatternsManager : IEnumerable
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that exports hatch patterns to a PAT file.&amp;nbsp;If a file with the same name already exists, it will be overwritten.</summary>
  /// <param name="DrawingHatchPatterns">
  ///     <summary>Input a single DrawingHatchPattern object or ObjectCollection that contains one or more DrawingHatchPattern objects to export.</summary>
  /// </param>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full file name of the PAT(.pat) file being saved to.</summary>
  /// </param>
  /// <returns />
  [DispId(117500417)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExportHatchPatterns([MarshalAs(UnmanagedType.IDispatch), In] object DrawingHatchPatterns, [MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [DispId(0)]
  DrawingHatchPattern this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the hatch pattern definitions from a PAT file.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String value that specifies the full file name of the PAT(.pat) file which contains hatch patterns.</summary>
  /// </param>
  /// <param name="PatternDefinitionNames">
  ///     <summary>Output String array that returns the names of the hatch pattern definitions in the PAT file.</summary>
  /// </param>
  /// <param name="Descriptions">
  ///     <summary>Output String array that returns the description strings of the hatch pattern definitions.The Descriptions and PatternDefinitionNames are returned in the same order within each array that the name and description to the name and the description of the same index will be the same pattern.</summary>
  /// </param>
  /// <returns />
  [DispId(117500418)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetHatchPatternDefinitions(
    [MarshalAs(UnmanagedType.BStr), In] string FullFileName,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] PatternDefinitionNames,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] Descriptions);

  [DispId(117500419)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void LoadHatchPatterns([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In] ref string[] PatternDefinitionNames);

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  _DrawingDocument Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
