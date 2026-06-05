// Decompiled with JetBrains decompiler
// Type: Inventor.ParameterTables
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

/// <summary>Creates and provides access to the parameters that were created as a result of reading in a spreadsheet.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("53D15C9C-4920-4B58-8804-8567A94D1643")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ParameterTables : IEnumerable
{
  [DispId(0)]
  ParameterTable this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new ParameterTable object, given an existing Excel document as input. Returns the resulting ParameterTable object. The first sheet in the Excel document is used.</summary>
  /// <param name="ExcelDocument">
  ///     <summary>Input String value that contains the full path to the Excel document.</summary>
  /// </param>
  /// <param name="StartCell">
  ///     <summary>Input String value that specifies the beginning cell to begin importing from, for example "A1".</summary>
  /// </param>
  /// <param name="Link">
  ///     <summary>Input Boolean value that specifies whether the Excel document is to be embedded or linked. True indicates it should be linked.</summary>
  /// </param>
  /// <returns />
  [DispId(50348289)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParameterTable AddExcelTable([MarshalAs(UnmanagedType.BStr), In] string ExcelDocument, [MarshalAs(UnmanagedType.BStr), In] string StartCell, [In] bool Link);
}
