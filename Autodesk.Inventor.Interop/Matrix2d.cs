// Decompiled with JetBrains decompiler
// Type: Inventor.Matrix2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>A 3x3 Matrix2d object. For more information, see the Transient Geometry article on the overviews section.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("DA33F19F-7C3F-11D3-B794-0060B0F159EF")]
[DefaultMember("GetMatrixData")]
[ComImport]
public interface Matrix2d
{
  /// <summary>Get the data defining this matrix.</summary>
  /// <param name="Cells">
  ///     <summary>Input/output Double that defines the matrix's cells.</summary>
  /// </param>
  /// <returns />
  [DispId(0)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetMatrixData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Cells);

  /// <summary>Method that sets the data defining this matrix.</summary>
  /// <param name="Cells">
  ///     <summary>Input/output Double that defines the matrix's cells.</summary>
  /// </param>
  /// <returns />
  [DispId(67111090)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutMatrixData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Cells);

  [DispId(67111091)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double get_Cell([In] int Row, [In] int Col);

  [DispId(67111091)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_Cell([In] int Row, [In] int Col, [In] double _param3);

  /// <summary>Get the determinant of this matrix2d.</summary>
  [DispId(67111093)]
  double Determinant { [DispId(67111093), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Get the translation portion of the matrix2d.</summary>
  [DispId(67111094)]
  Vector2d Translation { [DispId(67111094), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method to Invert this matrix2d.</summary>
  /// <returns />
  [DispId(67111092)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Invert();

  /// <summary>Get the coordinate system that this matrix2d maps to from the standard coordinate system.</summary>
  /// <param name="Origin">
  ///     <summary>Specifies the origin point.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Vextor for the X axis of the coordinate system.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Vextor for the Y axis of the coordinate system.</summary>
  /// </param>
  /// <returns />
  [DispId(67111095)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCoordinateSystem([MarshalAs(UnmanagedType.Interface)] out Point2d Origin, [MarshalAs(UnmanagedType.Interface)] out Vector2d XAxis, [MarshalAs(UnmanagedType.Interface)] out Vector2d YAxis);

  /// <summary>Sets this matrix2d to be the matrix2d that maps from the standard coordinate system to the specified coordinate system.</summary>
  /// <param name="Origin">
  ///     <summary>Origin point.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Vector for X axis of coordinate system.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Vector for Y axis of coordinate system.</summary>
  /// </param>
  /// <returns />
  [DispId(67111096)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCoordinateSystem([MarshalAs(UnmanagedType.Interface), In] Point2d Origin, [MarshalAs(UnmanagedType.Interface), In] Vector2d XAxis, [MarshalAs(UnmanagedType.Interface), In] Vector2d YAxis);

  /// <summary>Sets this matrix2d to be the matrix2d that maps from the 'from' coordinate system to the 'to' coordinate system.</summary>
  /// <param name="FromOrigin">
  ///     <summary>Origin point of 'from' coordinate system.</summary>
  /// </param>
  /// <param name="FromXAxis">
  ///     <summary>Vector of X axis of 'from' coordinate system.</summary>
  /// </param>
  /// <param name="FromYAxis">
  ///     <summary>Vector of Y axis of 'from' coordinate system.</summary>
  /// </param>
  /// <param name="ToOrigin">
  ///     <summary>Origin point of "to" coordinate system.</summary>
  /// </param>
  /// <param name="ToXAxis">
  ///     <summary>Vector of X axis of 'to' coordinate system.</summary>
  /// </param>
  /// <param name="ToYAxis">
  ///     <summary>Vector of Y axis of 'to' coordinate system.</summary>
  /// </param>
  /// <returns />
  [DispId(67111097)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToAlignCoordinateSystems(
    [MarshalAs(UnmanagedType.Interface), In] Point2d FromOrigin,
    [MarshalAs(UnmanagedType.Interface), In] Vector2d FromXAxis,
    [MarshalAs(UnmanagedType.Interface), In] Vector2d FromYAxis,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ToOrigin,
    [MarshalAs(UnmanagedType.Interface), In] Vector2d ToXAxis,
    [MarshalAs(UnmanagedType.Interface), In] Vector2d ToYAxis);

  /// <summary>Sets this matrix2d to the identity matrix2d.</summary>
  /// <returns />
  [DispId(67111098)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToIdentity();

  /// <summary>Sets this matrix2d to the matrix2d of rotation by the specified angle, through the specified origin.</summary>
  /// <param name="Angle">
  ///     <summary>Angle of rotation for new matrix2d.</summary>
  /// </param>
  /// <param name="Center">
  ///     <summary>Origin (center) of rotation.</summary>
  /// </param>
  /// <returns />
  [DispId(67111099)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToRotation([In] double Angle, [MarshalAs(UnmanagedType.Interface), In] Point2d Center);

  /// <summary>Sets to the matrix2d of rotation that would align the 'from' vector2d with the 'to' vector2d.</summary>
  /// <param name="From">
  ///     <summary>Input Vector object to align from.</summary>
  /// </param>
  /// <param name="To">
  ///     <summary>Input Vector object to align to.</summary>
  /// </param>
  /// <returns />
  [DispId(67111100)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToRotateTo([MarshalAs(UnmanagedType.Interface), In] Vector2d From, [MarshalAs(UnmanagedType.Interface), In] Vector2d To);

  /// <summary>Sets the translation portion of the matrix2d.</summary>
  /// <param name="Translation">
  ///     <summary>Vector of translation</summary>
  /// </param>
  /// <param name="ResetRotation">
  ///     <summary>Optional. If True, the rotation portion of the matrix2d is reset to identity.</summary>
  /// </param>
  /// <returns />
  [DispId(67111101)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTranslation([MarshalAs(UnmanagedType.Interface), In] Vector2d Translation, [In] bool ResetRotation = false);

  /// <summary>Compares this matrix2d for equality with the specified matrix2d</summary>
  /// <param name="Matrix2d">
  ///     <summary>Matrix2s to compare to.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Tolerance value for comparison.</summary>
  /// </param>
  /// <returns />
  [DispId(67111102)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEqualTo([MarshalAs(UnmanagedType.Interface), In] Matrix2d Matrix2d, [In] double Tolerance = 0.0);

  /// <summary>Set this matrix2d to the result of this transformation followed by the specified transformation (a pre multiplication of this matrix2d by the specified matrix2d).</summary>
  /// <param name="Matrix2d">
  ///     <summary>Matrix to use for pre-multiplication.</summary>
  /// </param>
  /// <returns />
  [DispId(67111103)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformBy([MarshalAs(UnmanagedType.Interface), In] Matrix2d Matrix2d);

  /// <summary>Pre multiply this matrix2d by the specified matrix2d, setting this matrix2d to the result.</summary>
  /// <param name="Matrix2d">
  ///     <summary>Matrix2d to multiply by.</summary>
  /// </param>
  /// <returns />
  [DispId(67111104 /*0x040008C0*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PreMultiplyBy([MarshalAs(UnmanagedType.Interface), In] Matrix2d Matrix2d);

  /// <summary>Post multiply this matrix2d by the specified matrix2d, setting this matrix2d to the result.</summary>
  /// <param name="Matrix2d">
  ///     <summary>Matrix2d to multiply by.</summary>
  /// </param>
  /// <returns />
  [DispId(67111105)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PostMultiplyBy([MarshalAs(UnmanagedType.Interface), In] Matrix2d Matrix2d);

  /// <summary>Creates a copy of this Matrix2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Matrix2d object.</summary>
  /// <returns />
  [DispId(67111106)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Matrix2d Copy();
}
