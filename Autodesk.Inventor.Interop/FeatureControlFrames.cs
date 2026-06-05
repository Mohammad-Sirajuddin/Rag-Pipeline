// Decompiled with JetBrains decompiler
// Type: Inventor.FeatureControlFrames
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

/// <summary>The FeatureControlFrames collection object provides access to all the feature control frame symbols on a sheet and provides methods to create additional ones.</summary>
[Guid("682CEB3B-365E-4863-B103-BCC368FBA896")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface FeatureControlFrames : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  FeatureControlFrame this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new FeatureControlFrameRows object.</summary>
  /// <returns />
  [DispId(117482753)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FeatureControlFrameRows CreateFeatureControlFrameRows();

  /// <summary>Method that creates a feature control frame symbol.</summary>
  /// <param name="LeaderPoints">
  ///     <summary>Input ObjectCollection containing a series of Point2d objects representing the leader originating at the symbol. The last item in the collection (even if it is the only item) can be a GeometryIntent object indicating a geometry to attach the leader to. A GeometryIntent object can be created using the Sheet.CreateGeometryIntent method. The ObjectCollection must contain at least one item, else the method will fail.</summary>
  /// </param>
  /// <param name="FeatureControlFrameRows">
  ///     <summary>Input FeatureControlFrameRows object containing the definition of the rows of the feature control frame. The FeatureControlFrameRows object is created using the CreateFeatureControlFrameRows method on the FeatureControlFrames collection object.</summary>
  /// </param>
  /// <param name="AllAroundSymbol">
  ///     <summary>Optional input Boolean that specifies whether to add the all-around indicator to the symbol. The diameter is specified in the leader style. Defaults to False.</summary>
  /// </param>
  /// <param name="DatumIdentifier">
  ///     <summary>Optional input String that specifies a datum identifier for the feature control frame. This argument is ignored if the associated style does not allow the specification of a datum identifier. This can be checked using the FeatureControlFrameStyle.AllowDatumIdentifier property. The string can contain symbols specified using the StyleOverride tag. For instance, use 'm' to specify m.</summary>
  /// </param>
  /// <param name="Notes">
  ///     <summary>Optional input String that specifies notes for the feature control frame symbol. The string can contain symbols specified using the StyleOverride tag. For example, use "&lt;StyleOverride Font='AIGDT'\&gt;m&lt;/StyleOverride&gt;" to specify .</summary>
  /// </param>
  /// <param name="FeatureControlFrameStyle">
  ///     <summary>Optional input FeatureControlFrameStyle object which specifies the feature control frame style to use for the symbol. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies the layer to use for the symbol. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117482754)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FeatureControlFrame Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection LeaderPoints,
    [MarshalAs(UnmanagedType.Interface), In] FeatureControlFrameRows FeatureControlFrameRows,
    [In] bool AllAroundSymbol = false,
    [MarshalAs(UnmanagedType.BStr), In] string DatumIdentifier = "",
    [MarshalAs(UnmanagedType.BStr), In] string Notes = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object FeatureControlFrameStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);
}
