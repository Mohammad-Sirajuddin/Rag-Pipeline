// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingWeldingSymbols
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

/// <summary>DrawingWeldingSymbols Collection Object.</summary>
[Guid("F50CF2B2-B7A2-420E-8D2B-FFC81363875D")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DrawingWeldingSymbols : IEnumerable
{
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
  DrawingWeldingSymbol this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a drawing welding symbol.</summary>
  /// <param name="LeaderPoints">
  ///     <summary>Input ObjectCollection containing a series of Point2d objects representing the leader originating at the symbol.  The last item in the collection (even if it is the only item) can be a GeometryIntent object indicating a geometry to attach the leader to.  A GeometryIntent object can be created using the Sheet.CreateGeometryIntent method.  The ObjectCollection must contain at least one item, else the method will fail.</summary>
  /// </param>
  /// <param name="Definitions">
  ///     <summary>Input DrawingWeldingSymbolDefinitions object that defines the input for the DrawingWeldingSymbol. A DrawingWeldingSymbolDefinitions  object can be created using the DrawingWeldingSymbols.CreateDefinitions method. It can also be obtained from an existing DrawingWeldingSymbol object.</summary>
  /// </param>
  /// <param name="WeldSymbolStyle">
  ///     <summary>Optional input WeldSymbolStyle object to specify the weld symbol style for the object.</summary>
  /// </param>
  /// <returns />
  [DispId(117502977)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingWeldingSymbol Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection LeaderPoints,
    [MarshalAs(UnmanagedType.Interface), In] DrawingWeldingSymbolDefinitions Definitions,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object WeldSymbolStyle);

  /// <summary>Method that creates a drawing welding symbol definitions object.</summary>
  /// <returns />
  [DispId(117502978)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingWeldingSymbolDefinitions CreateDefinitions();
}
