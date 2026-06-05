// Decompiled with JetBrains decompiler
// Type: Inventor.AuxiliaryFeatureIndicators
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

/// <summary>The AuxiliaryFeatureIndicators object allows to access the auxiliary feature indicators within a feature control frame symbol.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("79F35ED8-558E-4A50-92EC-BF0A705BCE30")]
[ComImport]
public interface AuxiliaryFeatureIndicators : IEnumerable
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a new AuxiliaryFeatureIndicator. The newly created AuxiliaryFeatureIndicator object is returned.</summary>
  /// <param name="SymbolType">
  ///     <summary>Input AuxiliaryFeatureIndicatorSymbolTypeEnum  value that specifies the symbol type of the auxiliary feature indicator.</summary>
  /// </param>
  /// <param name="FieldOneText">
  ///     <summary>Input String value that specifies the formatted text for the first text field of auxiliary feature indicator.</summary>
  /// </param>
  /// <param name="FieldTwoText">
  ///     <summary>Input String value that specifies the formatted text for the second  text field of auxiliary feature indicator.</summary>
  /// </param>
  /// <returns />
  [DispId(117501953 /*0x0700F001*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AuxiliaryFeatureIndicator Add(
    [In] AuxiliaryFeatureIndicatorSymbolTypeEnum SymbolType,
    [MarshalAs(UnmanagedType.BStr), In] string FieldOneText = "",
    [MarshalAs(UnmanagedType.BStr), In] string FieldTwoText = "");

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(0)]
  AuxiliaryFeatureIndicator this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
