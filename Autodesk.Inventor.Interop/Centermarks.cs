// Decompiled with JetBrains decompiler
// Type: Inventor.Centermarks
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

/// <summary>The Centermarks collection object provides access to all the center marks on a sheet and provides functionality to create new center marks.</summary>
[Guid("0945D4EC-0E81-4062-8AC1-E4DE4BB8CBF9")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface Centermarks : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  Centermark this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a center mark relative to drawing geometry. This can result in a center mark at the origin of a punch center if the specified geometry is the edge of a punch and the AtPunchCenter argument is true.</summary>
  /// <param name="Intent">
  ///     <summary>Specifies the entity to create the center mark relative to. This is typically a circular or elliptical drawing curve but can be any drawing curve when it's the edge of a punch feature and you're creating the center point at the origin of the punch. The GeometryIntent object can be created using the CreateGeometryIntent method on the Sheet object.</summary>
  /// </param>
  /// <param name="ExtensionLinesVisible">
  ///     <summary>Optional input Boolean that specifies if the extension lines should be visible in the created center mark.</summary>
  /// </param>
  /// <param name="AtPunchCenter">
  ///     <summary>Optional input Boolean that specifies if the input geometry is the edge of the punch feature the center mark should be created at the origin of the punch feature instead of the center of the input geometry.</summary>
  /// </param>
  /// <param name="CentermarkStyle">
  ///     <summary>Object that specifies the center mark style to use for the center mark. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Object that specifies the layer to use for the center mark. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117478913)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Centermark Add(
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent Intent,
    [In] bool ExtensionLinesVisible = true,
    [In] bool AtPunchCenter = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CentermarkStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a center mark that represents the work feature within the drawing view.</summary>
  /// <param name="WorkFeature">
  ///     <summary>Specifies the work feature to create the center mark for. This can be a WorkPoint or WorkAxis object. In the case of a WorkAxis object, the work axis must be oriented so it is normal to the plane of the sheet. If an work axis is provided that does not meet this criteria the method will fail.</summary>
  /// </param>
  /// <param name="DrawingView">
  ///                 <summary>Specifies the drawing view to create the center mark within.
  /// When working with an assembly the input WorkPoint or WorkAxis must always be with respect to the top-level. This means that work points or axes that exist within the parts or sub-assemblies must be represented by WorkPointProxy or WorkAxisProxy objects.</summary>
  ///             </param>
  /// <param name="CentermarkStyle">
  ///     <summary>Object that specifies the center mark style to use for the center mark. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Object that specifies the layer to use for the center mark. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117478914)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Centermark AddByWorkFeature(
    [MarshalAs(UnmanagedType.IDispatch), In] object WorkFeature,
    [MarshalAs(UnmanagedType.Interface), In] DrawingView DrawingView,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object CentermarkStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);

  /// <summary>Method that creates a center mark at the center of gravity of the model in the input drawing view. This will fail in the case where the view does not contain any solid parts.</summary>
  /// <param name="DrawingView">
  ///     <summary>Specifies the view to create the center mark for.</summary>
  /// </param>
  /// <param name="CentermarkStyle">
  ///     <summary>Object that specifies the center mark style to use for the center mark. If not specified, the style defined by the active standard is used.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Object that specifies the layer to use for the center mark. If not specified, the layer defined by the active standard is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117478915)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Centermark AddByCenterOfGravity([MarshalAs(UnmanagedType.Interface), In] DrawingView DrawingView, [MarshalAs(UnmanagedType.Struct), In, Optional] object CentermarkStyle, [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer);
}
