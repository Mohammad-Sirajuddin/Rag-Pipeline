// Decompiled with JetBrains decompiler
// Type: Inventor.SketchLines3D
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

/// <summary>The SketchLines3D object provides access to all of the objects in a sketch and provides methods to create additional sketch lines. See the article in the overviews section.</summary>
[Guid("3A62D311-C21A-4DD3-83C0-A23507CA385E")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SketchLines3D : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  SketchLine3D this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new sketch line based on the two input points. The new sketch line is returned.</summary>
  /// <param name="StartPoint">
  ///     <summary>Input object that defines the start point of the line. This can be either a vertex object, a workpoint, a SketchPoint, or an existing SketchPoint3D object. If an existing sketch point is input, that point becomes the line's start point.</summary>
  /// </param>
  /// <param name="EndPoint">
  ///     <summary>Input object that defines the end point of the line. This can be either a vertex object, a workpoint, a SketchPoint, or an existing SketchPoint3D object. If an existing sketch point is input, that point becomes the line's end point.</summary>
  /// </param>
  /// <param name="UseAutoBend">
  ///     <summary>Optional input Boolean that indicates whether a bend should be automatically applied if the StartPoint or the EndPoint is shared by another sketch line. The default is True, which means that the bend will be automatically applied.</summary>
  /// </param>
  /// <param name="BendRadius">
  ///     <summary>Optional input variant that defines the radius of the auto-bend. If the UseAutoBend flag is set to true and this variant is not supplied, a default value is used for the bend radius. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83937537)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchLine3D AddByTwoPoints(
    [MarshalAs(UnmanagedType.IDispatch), In] object StartPoint,
    [MarshalAs(UnmanagedType.IDispatch), In] object EndPoint,
    [In] bool UseAutoBend = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BendRadius);
}
