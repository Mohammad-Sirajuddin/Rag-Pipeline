// Decompiled with JetBrains decompiler
// Type: Inventor.SketchEquationCurves3D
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

/// <summary>The SketchEquationCurves3D object provides access to all the equation curves in a 3D sketch and supports the ability to create new equation curves.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("01BAC9F1-F900-4E57-9FDB-F12232AEC9D2")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SketchEquationCurves3D : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  SketchEquationCurve3D this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Creates a new sketch equation curve in a 3D sketch.</summary>
  /// <param name="CoordinateSystemType">
  ///     <summary>Enum value indicating if the coordinate system being used is Cartesian, Cylindrical, or Spherical.</summary>
  /// </param>
  /// <param name="XValueOrRadius">
  ///     <summary>Expression that defines the equation for the X value when using a Cartesian coordinate system and the radius when using a Cylindrical or Spherical coordinate system.</summary>
  /// </param>
  /// <param name="YValueOrTheta">
  ///     <summary>Expression that defines the equation for the Y value when using a Cartesian coordinate system and the theta value (or angle from the X axis) when using a Cylindrical coordinate system, and the theta value (or azimuth) for a spherical coordinate system.</summary>
  /// </param>
  /// <param name="ZValueOrPhi">
  ///     <summary>Expression that defines the equation for the Z value when using a Cartesian or Cylindrical coordinate system, and the phi value (or inclination) for a spherical coordinate system.</summary>
  /// </param>
  /// <param name="MinValue">
  ///     <summary>Expression defining the minimum value of “t”.</summary>
  /// </param>
  /// <param name="MaxValue">
  ///     <summary>Expression defining the maximum value of “t”.</summary>
  /// </param>
  /// <returns />
  [DispId(84019713)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchEquationCurve3D Add(
    [In] CoordinateSystemTypeEnum CoordinateSystemType,
    [MarshalAs(UnmanagedType.BStr), In] string XValueOrRadius,
    [MarshalAs(UnmanagedType.BStr), In] string YValueOrTheta,
    [MarshalAs(UnmanagedType.BStr), In] string ZValueOrPhi,
    [MarshalAs(UnmanagedType.Struct), In] object MinValue,
    [MarshalAs(UnmanagedType.Struct), In] object MaxValue);

  /// <summary>Function that evaluates the provided expression and returns whether it is a valid expression or not.&amp;nbsp;This can be useful when you allow the user to enter an expression and verify that it is valid before attempting to use it.</summary>
  /// <param name="Expression">
  ///     <summary>Input String value that contains the expression to evaluate.</summary>
  /// </param>
  /// <param name="Unit">
  ///     <summary>Input variant value that specifies the unit type the expression is to be evaluated with. You specify a unit type using a value from UnitsTypeEnum or a string that describes a unit. For example, both of the following are valid unit specifiers for inch: kInchLengthUnits and "in." String specifiers are typically used for units that are not defined in the enum list. For example, the volume measure for cubic inches is not defined in the enum list but you can specify it using the string "in in in” or “in^3”.</summary>
  /// </param>
  /// <returns />
  [DispId(84019714)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsValidExpression([MarshalAs(UnmanagedType.BStr), In] string Expression, [MarshalAs(UnmanagedType.Struct), In] object Unit);
}
