// Decompiled with JetBrains decompiler
// Type: Inventor.SketchedSymbols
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

/// <summary>The SketchedSymbols collection object provides access to the objects on a specific sheet. It also provides the ability to place sketched symbols onto a sheet. See the article in the overviews section.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("A907AED9-A78F-11D5-8DF8-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SketchedSymbols : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  SketchedSymbol this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(117449473)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchedSymbol _Add([MarshalAs(UnmanagedType.Struct), In] object SketchedSymbolDefinition, [MarshalAs(UnmanagedType.Interface), In] Point2d Position, [MarshalAs(UnmanagedType.Struct), In, Optional] object PromptStrings);

  /// <summary>Method that places a sketched symbol onto the sheet.</summary>
  /// <param name="SketchedSymbolDefinition">
  ///     <summary>Input Variant that specifies which SketchedSymbolDefinition to use. The input for the argument can be either a SketchedSymbolDefinition object or string containing the name of an existing SketchedSymbolDefinition object.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input that specifies the location on the sheet to place the sketched symbol instance.</summary>
  /// </param>
  /// <param name="Rotation">
  ///     <summary>The rotation of the symbol, in radians.</summary>
  /// </param>
  /// <param name="Scale">
  ///     <summary>The scale of the symbol.</summary>
  /// </param>
  /// <param name="PromptStrings">
  ///     <summary>Optional input array of Strings that specifies the input strings to use as input for prompted text fields that my be present in the sketched symbol definition. If prompted strings exist in the sketched symbol definition you must supply input strings through this argument or this method will fail. The prompt strings and their order are obtained by querying the TextBox objects in the SketchedSymbolDefinition. The order they're returned by the TextBoxes collection is the same order the input strings need to be supplied in the PromptStrings array.</summary>
  /// </param>
  /// <returns />
  [DispId(117449474)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchedSymbol Add(
    [MarshalAs(UnmanagedType.Struct), In] object SketchedSymbolDefinition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] double Rotation = 0.0,
    [In] double Scale = 1.0,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PromptStrings);

  /// <summary>Method that places a sketched symbol with a leader.</summary>
  /// <param name="SketchedSymbolDefinition">
  ///     <summary>Input Variant that specifies which SketchedSymbolDefinition to use.  The input for the argument can be either a SketchedSymbolDefinition object or string containing the name of an existing SketchedSymbolDefinition object.</summary>
  /// </param>
  /// <param name="LeaderPoints">
  ///     <summary>Input ObjectCollection containing a series of Point2d objects representing the leader originating at the symbol.  The last item in the collection (even if it is the only item) can be a GeometryIntent object indicating a geometry to attach the leader to.  A GeometryIntent object can be created using the Sheet.CreateGeometryIntent method.  The ObjectCollection must contain at least one item, else the method will fail.</summary>
  /// </param>
  /// <param name="Rotation">
  ///     <summary>Optional input double that specifies a rotation angle for the symbol in radians. If not specified, a default value of 0 is used, indicating that no rotation is applied.</summary>
  /// </param>
  /// <param name="Scale">
  ///     <summary>Optional input double that specifies a scale for the symbol in radians. If not specified, a default value of 1 is used, indicating that no scaling is applied.</summary>
  /// </param>
  /// <param name="PromptStrings">
  ///     <summary>Optional input array of Strings that specifies the input strings to use as input for prompted text fields that my be present in the sketched symbol definition.  If prompted strings exist in the sketched symbol definition you must supply input strings through this argument or this method will fail.  The prompt strings and their order are obtained by querying the TextBox objects in the SketchedSymbolDefinition.  The order they’re returned by the TextBoxes collection is the same order the input strings need to be supplied in the PromptStrings array.</summary>
  /// </param>
  /// <param name="SymbolClipping">
  ///     <summary>Optional input Boolean that indicates whether to trim the annotations applied to the symbol.  If True, the annotations are trimmed.  If not specified, a value of True is used.</summary>
  /// </param>
  /// <param name="Static">
  ///     <summary>Optional input Boolean that indicates whether to show the scale and rotation grip points on the symbol.  If True, the grip points are disabled.  If not specified, a value of False is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117449475)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchedSymbol AddWithLeader(
    [MarshalAs(UnmanagedType.Struct), In] object SketchedSymbolDefinition,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection LeaderPoints,
    [In] double Rotation = 0.0,
    [In] double Scale = 1.0,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PromptStrings,
    [In] bool SymbolClipping = true,
    [In] bool Static = false);
}
