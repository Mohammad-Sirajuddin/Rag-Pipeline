// Decompiled with JetBrains decompiler
// Type: Inventor.Matrix
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>A 4x4 Matrix object. For more information, see the Transient Geometry article in the overviews section.</summary>
[Guid("CB69F171-558E-11D3-B793-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("GetMatrixData")]
[ComImport]
public interface Matrix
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
  [DispId(67110962)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutMatrixData([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Cells);

  [DispId(67110963)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double get_Cell([In] int Row, [In] int Col);

  [DispId(67110963)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_Cell([In] int Row, [In] int Col, [In] double _param3);

  /// <summary>Invert this matrix.</summary>
  /// <returns />
  [DispId(67110965)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Invert();

  /// <summary>Get the determinant of this matrix.</summary>
  [DispId(67110966)]
  double Determinant { [DispId(67110966), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Get the translation portion of the matrix.</summary>
  [DispId(67110967)]
  Vector Translation { [DispId(67110967), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Get the coordinate system that this matrix maps to from the standard coordinate system.</summary>
  /// <param name="Origin">
  ///     <summary>Output Point object that defines the origin of the coordinate system.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Output Vector object that defines the X-axis vector of the coordinate system.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Output Vector object that defines the Y-axis vector of the coordinate system.</summary>
  /// </param>
  /// <param name="ZAxis">
  ///     <summary>Output Vector object that defines the Z-axis vector of the coordinate system.</summary>
  /// </param>
  /// <returns />
  [DispId(67110968)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCoordinateSystem([MarshalAs(UnmanagedType.Interface)] out Point Origin, [MarshalAs(UnmanagedType.Interface)] out Vector XAxis, [MarshalAs(UnmanagedType.Interface)] out Vector YAxis, [MarshalAs(UnmanagedType.Interface)] out Vector ZAxis);

  /// <summary>Sets this matrix to be the matrix that maps from the standard coordinate system to the specified coordinate system.</summary>
  /// <param name="Origin">
  ///     <summary>Input Point object that defines the origin of the coordinate system.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Input Vector object that defines the X-axis vector of the coordinate system.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Input Vector object that defines the Y-axis vector of the coordinate system.</summary>
  /// </param>
  /// <param name="ZAxis">
  ///     <summary>Input Vector object that defines the Z-axis vector of the coordinate system.</summary>
  /// </param>
  /// <returns />
  [DispId(67110969)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCoordinateSystem([MarshalAs(UnmanagedType.Interface), In] Point Origin, [MarshalAs(UnmanagedType.Interface), In] Vector XAxis, [MarshalAs(UnmanagedType.Interface), In] Vector YAxis, [MarshalAs(UnmanagedType.Interface), In] Vector ZAxis);

  /// <summary>Sets this matrix to be the matrix that maps from the 'from' coordinate system to the 'to' coordinate system.</summary>
  /// <param name="FromOrigin">
  ///     <summary>Input Point object that defines the origin to map the coordinate system from.</summary>
  /// </param>
  /// <param name="FromXAxis">
  ///     <summary>Input Vector object that defines the X-axis to map the coordinate system from.</summary>
  /// </param>
  /// <param name="FromYAxis">
  ///     <summary>Input Vector object that defines the Y-axis to map the coordinate system from.</summary>
  /// </param>
  /// <param name="FromZAxis">
  ///     <summary>Input Vector object that defines the Z-axis to map the coordinate system from.</summary>
  /// </param>
  /// <param name="ToOrigin">
  ///     <summary>Input Point object that defines the origin to map the coordinate system to.</summary>
  /// </param>
  /// <param name="ToXAxis">
  ///     <summary>Input Vector object that defines the X-axis to map the coordinate system to.</summary>
  /// </param>
  /// <param name="ToYAxis">
  ///     <summary>Input Vector object that defines the Y-axis to map the coordinate system to.</summary>
  /// </param>
  /// <param name="ToZAxis">
  ///     <summary>Input Vector object that defines the Z-axis to map the coordinate system to.</summary>
  /// </param>
  /// <returns />
  [DispId(67110970)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToAlignCoordinateSystems(
    [MarshalAs(UnmanagedType.Interface), In] Point FromOrigin,
    [MarshalAs(UnmanagedType.Interface), In] Vector FromXAxis,
    [MarshalAs(UnmanagedType.Interface), In] Vector FromYAxis,
    [MarshalAs(UnmanagedType.Interface), In] Vector FromZAxis,
    [MarshalAs(UnmanagedType.Interface), In] Point ToOrigin,
    [MarshalAs(UnmanagedType.Interface), In] Vector ToXAxis,
    [MarshalAs(UnmanagedType.Interface), In] Vector ToYAxis,
    [MarshalAs(UnmanagedType.Interface), In] Vector ToZAxis);

  /// <summary>Sets this matrix to the identity matrix.</summary>
  /// <returns />
  [DispId(67110971)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToIdentity();

  /// <summary>Sets this matrix to the matrix of rotation by the specified angle, through the specified origin, around the specified axis.</summary>
  /// <param name="Angle">
  ///     <summary>Input Double that specifies the angle of rotation.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Input Vector object.</summary>
  /// </param>
  /// <param name="Center">
  ///     <summary>Input Point object that specifies the origin.</summary>
  /// </param>
  /// <returns />
  [DispId(67110972)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToRotation([In] double Angle, [MarshalAs(UnmanagedType.Interface), In] Vector Axis, [MarshalAs(UnmanagedType.Interface), In] Point Center);

  /// <summary>Sets to the matrix of rotation that would align the 'from' vector with the 'to' vector. The optional Axis argument may be used when the two vectors are parallel and in opposite directions to specify a specific solution, but is otherwise ignored.</summary>
  /// <param name="From">
  ///     <summary>Input Vector object to align from.</summary>
  /// </param>
  /// <param name="To">
  ///     <summary>Input Vector object to align to.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Input Vector object.</summary>
  /// </param>
  /// <returns />
  [DispId(67110973)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToRotateTo([MarshalAs(UnmanagedType.Interface), In] Vector From, [MarshalAs(UnmanagedType.Interface), In] Vector To, [MarshalAs(UnmanagedType.Interface), In, Optional] Vector Axis);

  /// <summary>Sets the translation portion of the matrix. If the optional ResetRotation flag is True, the rotation portion of the matrix is reset to identity.</summary>
  /// <param name="Translation">
  ///     <summary>Input Vector that specifies the new translation portion of the matrix.</summary>
  /// </param>
  /// <param name="ResetRotation">
  ///     <summary>Optional input Boolean that indicates whether to reset to rotation portion of the matrix to identity.</summary>
  /// </param>
  /// <returns />
  [DispId(67110974)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTranslation([MarshalAs(UnmanagedType.Interface), In] Vector Translation, [In] bool ResetRotation = false);

  /// <summary>Compares this matrix for equality with the specified matrix.</summary>
  /// <param name="Matrix">
  ///     <summary>Input Matrix object that specifies matrix to compare.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input Double that specifies the tolerance to be used when determining whether the matrices are equal.</summary>
  /// </param>
  /// <returns />
  [DispId(67110975)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsEqualTo([MarshalAs(UnmanagedType.Interface), In] Matrix Matrix, [In] double Tolerance = 0.0);

  /// <summary>Method that sets this matrix to the result of this transformation followed by the specified transformation (a pre-multiplication of this matrix by the specified matrix).</summary>
  /// <param name="Matrix">
  ///     <summary>Input Matrix object that specifies the matrix to transform by.</summary>
  /// </param>
  /// <returns />
  [DispId(67110976 /*0x04000840*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void TransformBy([MarshalAs(UnmanagedType.Interface), In] Matrix Matrix);

  /// <summary>Method that post-multiplies this matrix by the specified matrix, setting this matrix to the result.</summary>
  /// <param name="Matrix">
  ///     <summary>Input Matrix object that specifies the matrix to pre-multiply by.</summary>
  /// </param>
  /// <returns />
  [DispId(67110977)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PreMultiplyBy([MarshalAs(UnmanagedType.Interface), In] Matrix Matrix);

  /// <summary>Method that post-multiplies this matrix by the specified matrix, setting this matrix to the result.</summary>
  /// <param name="Matrix">
  ///     <summary>Input Matrix object that specifies the matrix to post-multiply by.</summary>
  /// </param>
  /// <returns />
  [DispId(67110978)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PostMultiplyBy([MarshalAs(UnmanagedType.Interface), In] Matrix Matrix);

  /// <summary>Creates a copy of this Matrix object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Matrix object.</summary>
  /// <returns />
  [DispId(67110979)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Matrix Copy();

  [DispId(67110964)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void MultiplyBy([MarshalAs(UnmanagedType.Interface), In] Matrix Matrix);
}
