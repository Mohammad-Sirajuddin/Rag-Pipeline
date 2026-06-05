// Decompiled with JetBrains decompiler
// Type: Inventor.EdgeSymbols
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

/// <summary>EdgeSymbols Object.</summary>
[Guid("9A917045-FC78-420D-A66B-02995B225385")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface EdgeSymbols : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  EdgeSymbol this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a new edge symbol definition.</summary>
  /// <param name="ValuePositionType">
  ///     <summary>Optional input EdgeSymbolValuePositionTypeEnum   indicating the text position type of the edge symbol. If not provided, this defaults to kEdgeSymbolValueDirectionVertical.</summary>
  /// </param>
  /// <param name="IndicationType">
  ///     <summary>Optional input EdgeSymbolIndicationTypeEnum   indicating the indication type. If not provided, this defaults to kAllEdgesIndicationType.</summary>
  /// </param>
  /// <param name="SymbolOptions">
  ///                 <summary>Optional input NameValueMap to specify more options for the definition. Below are the options can be specified:
  /// 
  /// Name = RangeOfValues. Value = Boolean indicating if use the range of values. If not provided, this defaults to False.
  /// 
  /// Name = StatesOfAllEdgesAroundProfile. Value = Boolean indicating the states of all edges around the profile of a part. If not provided, this defaults to False.
  /// 
  /// Name = SidesDefined. Value = Boolean indicating the states of all edges around the profile of a part with sides clearly defined. If not provided, this defaults to False.
  /// 
  /// Name = ReferenceToISO. Value = Boolean indicating whether to reference to ISO 13715. If not provided, this defaults to False.
  /// 
  /// Name = VerticalValue. Value = String value indicating the vertical value. This is applicable when the ValuePositionType is set to kEdgeSymbolValueVerticalDirectionDefined or kEdgeSymbolValueVerticalAndHorizontalDirectionDefined. The value should contain at least a sign “+”, “-” or “±”, and if “±” is specified a number should be specified along with it.
  /// 
  /// Name = VerticalValueLower. Value = String value indicating the vertical value lower. This is applicable when the RangeOfValues is set to True and ValuePositionType is set to kEdgeSymbolValueVerticalDirectionDefined or kEdgeSymbolValueVerticalAndHorizontalDirectionDefined. The value should contain at least a sign “+”, “-” or “±”, and if “±” is specified a number should be specified along with it.
  /// 
  /// Name = HorizontalValue. Value = String value indicating the horizontal value. This is applicable when the ValuePositionType is set to kEdgeSymbolValueHorizontalDirectionDefined or kEdgeSymbolValueVerticalAndHorizontalDirectionDefined. The value should contain at least a sign “+”, “-” or “±”, and if “±” is specified a number should be specified along with it.
  /// 
  /// Name = HorizontalValueLower. Value = String value indicating the horizontal value lower. This is applicable when the RangeOfValues is set to True and the ValuePositionType is set to kEdgeSymbolValueHorizontalDirectionDefined or kEdgeSymbolValueVerticalAndHorizontalDirectionDefined. The value should contain at least a sign “+”, “-” or “±”, and if “±” is specified a number should be specified along with it.
  /// 
  /// Name = UndefinedValue. Value = String value indicating the direction undefined value. This is applicable when the ValuePositionType is set to kEdgeSymbolValueDirectionUndefined. The value should contain at least a sign “+”, “-” or “±”, and if “±” is specified a number should be specified along with it.
  /// 
  /// Name = UndefinedValueLower. Value = String value indicating the direction undefined value lower. This is applicable when the RangeOfValues is set to True and ValuePositionType is set to kEdgeSymbolValueDirectionUndefined. The value should contain at least a sign “+”, “-” or “±”, and if “±” is specified a number should be specified along with it.
  /// 
  /// Name = Edges. Value = String value indicating the edges text. This is applicable when the SidesDefined is set to True.</summary>
  ///             </param>
  /// <returns />
  [DispId(117506306)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EdgeSymbolDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ValuePositionType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object IndicationType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object SymbolOptions);

  /// <summary>Method that creates a new edge symbol. The newly created EdgeSymbol object is returned.</summary>
  /// <param name="LeaderPoints">
  ///     <summary>Input ObjectCollection object containing a series of Point2d objects representing the leader originating at the edge symbol. The last item in the collection (even if it is the only item) can be a GeometryIntent object indicating a geometry to attach the leader to. A GeometryIntent object can be created using the Sheet.CreateGeometryIntent method. The ObjectCollection must contain at least one item, else the method will fail.</summary>
  /// </param>
  /// <param name="EdgeSymbolDefinition">
  ///     <summary>Input EdgeSymbolDefinition object that defines the edge symbol to create.</summary>
  /// </param>
  /// <returns />
  [DispId(117506305)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EdgeSymbol Add([MarshalAs(UnmanagedType.Interface), In] ObjectCollection LeaderPoints, [MarshalAs(UnmanagedType.Interface), In] EdgeSymbolDefinition EdgeSymbolDefinition);

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();
}
