// Decompiled with JetBrains decompiler
// Type: Inventor.PunchNotes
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

/// <summary>The PunchNotes collection object provides access to all of the punch notes on the sheet.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("46D8F255-F1A2-4C52-8D4B-29C02C8198FF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface PunchNotes : IEnumerable
{
  /// <summary>Method that creates a punch note on the sheet based on the \input punch edge.</summary>
  /// <param name="Position">
  ///     <summary>Input Point2d that specifies the position of the punch note on the sheet.</summary>
  /// </param>
  /// <param name="PunchEdge">
  ///     <summary>Input GeometryIntent object that specifies the punch geomery to create the note for. The GeometryIntent object defines the geometry (typically a curve but can also be a center mark that represents the origin of a punch) and the location on the geometry where the note will point. If the GeometryIntent does not represent a punch edge or punch center, the method returns an error.</summary>
  /// </param>
  /// <param name="DimensionStyle">
  ///     <summary>Optional input Variant that specifies which dimension style to use for the note. The dimension style can be specified by providing the name of an existing style or by supplying a DimensionStyle object.</summary>
  /// </param>
  /// <returns />
  [DispId(117491201)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PunchNote Add([MarshalAs(UnmanagedType.Interface), In] Point2d Position, [MarshalAs(UnmanagedType.Interface), In] GeometryIntent PunchEdge, [MarshalAs(UnmanagedType.Struct), In, Optional] object DimensionStyle);

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  PunchNote this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();
}
