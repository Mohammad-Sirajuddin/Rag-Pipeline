// Decompiled with JetBrains decompiler
// Type: Inventor.ModelDatumReferenceFrames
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

/// <summary>ModelDatumReferenceFrames Object.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[Guid("10F5BF67-5FAB-44DD-B1D8-BCE056E71000")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ModelDatumReferenceFrames : IEnumerable
{
  [DispId(84062211)]
  Inventor.Application _Application { [DispId(84062211), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  ModelDatumReferenceFrame this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Adds a new ModelDatumReferenceFrame object.</summary>
  /// <param name="Definition">
  ///     <summary>Input ModelDatumReferenceFrameDefinition object that specifies the inputs to create a new ModelDatumReferenceFrame.</summary>
  /// </param>
  /// <param name="ClientId">
  ///     <summary>Optional input String value that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}".</summary>
  /// </param>
  /// <returns />
  [DispId(84062209)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelDatumReferenceFrame Add([MarshalAs(UnmanagedType.Interface), In] ModelDatumReferenceFrameDefinition Definition, [MarshalAs(UnmanagedType.Struct), In, Optional] object ClientId);

  /// <summary>Creates a model datum reference frame definition.</summary>
  /// <param name="CoordinateSystem">
  ///     <summary>Input Matrix that specifies the model datum reference frame coordinate system.</summary>
  /// </param>
  /// <param name="PrimaryDatum">
  ///     <summary>Input ModelToleranceFeature object that specifies the primary datum.</summary>
  /// </param>
  /// <param name="SecondaryDatum">
  ///     <summary>Optional  input ModelToleranceFeature object that specifies the secondary datum.</summary>
  /// </param>
  /// <param name="TertiaryDatum">
  ///     <summary>Optional  input ModelToleranceFeature object that specifies the tertiary datum.</summary>
  /// </param>
  /// <returns />
  [DispId(84062210)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelDatumReferenceFrameDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] Matrix CoordinateSystem,
    [MarshalAs(UnmanagedType.Interface), In] ModelToleranceFeature PrimaryDatum,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object SecondaryDatum,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TertiaryDatum);
}
