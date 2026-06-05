// Decompiled with JetBrains decompiler
// Type: Inventor.ImportedComponents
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

/// <summary>ImportedComponents Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("D2F65CFD-A8D7-44D1-8262-9FD5BCA8FECA")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ImportedComponents : IEnumerable
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new ImportedComponent object using the information supplied by the input ImportedComponentDefinition object. Returns the imported component.</summary>
  /// <param name="Definition">
  ///     <summary>Input ImportedComponentDefinition object that defines the imported component.</summary>
  /// </param>
  /// <returns />
  [DispId(84046849)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ImportedComponent Add([MarshalAs(UnmanagedType.Interface), In] ImportedComponentDefinition Definition);

  /// <summary>Method that creates a new ImportedComponentDefinition object.&amp;nbsp;The returned definition provides access to all of the items in the file that can be imported.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the full filename of a CAD file.</summary>
  /// </param>
  /// <returns />
  [DispId(84046850)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ImportedComponentDefinition CreateDefinition([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  [DispId(0)]
  ImportedComponent this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new ImportedComponentDefinition object.&amp;nbsp;Suitable for online import like FDX.</summary>
  /// <param name="exchangeUrn">
  ///     <summary>Input string that specifies the Data Exchange urn.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Optional input NameValueMap that specifies additional options. This is ignored at present.</summary>
  /// </param>
  /// <returns />
  [DispId(84046851)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ImportedComponentDefinition CreateDataExchangeDefinition([MarshalAs(UnmanagedType.BStr), In] string exchangeUrn, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);
}
