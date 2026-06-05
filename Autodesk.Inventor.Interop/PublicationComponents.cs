// Decompiled with JetBrains decompiler
// Type: Inventor.PublicationComponents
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

/// <summary>PublicationComponents collection object.</summary>
[Guid("9FC0A05F-E541-4E76-ADD5-AD36E875A620")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface PublicationComponents : IEnumerable
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  PublicationComponent this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that adds a new PublicationComponent object.</summary>
  /// <param name="FullDocumentName">
  ///     <summary />
  /// </param>
  /// <param name="IsAnyCAD">
  ///     <summary />
  /// </param>
  /// <param name="Position">
  ///     <summary />
  /// </param>
  /// <param name="FactoryTableRow">
  ///     <summary />
  /// </param>
  /// <param name="CustomMemberDestination">
  ///     <summary />
  /// </param>
  /// <param name="CustomInput">
  ///     <summary />
  /// </param>
  /// <param name="Options">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(134220289 /*0x08000A01*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PublicationComponent Add(
    [MarshalAs(UnmanagedType.BStr), In] string FullDocumentName,
    [In] bool IsAnyCAD,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Position,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object FactoryTableRow,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomMemberDestination,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CustomInput,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  [DispId(134220290 /*0x08000A02*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool HasRootComponent();
}
