// Decompiled with JetBrains decompiler
// Type: Inventor.Polyline3d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Polyline3d object is a mathematical utility object that represents a set of connected line segments. It is a transient object that is never shown graphically or saved in the Inventor document.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("C9EBE756-798A-4E78-8CC4-DA91D7737321")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface Polyline3d
{
  /// <summary>Property that returns an evaluator object for the curve. The evaluator supports general curve evaluation functions.</summary>
  [DispId(67131649)]
  CurveEvaluator Evaluator { [DispId(67131649), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns the points defining the shape of the polyline.</summary>
  /// <param name="Points">
  ///     <summary>Output array of Doubles that contains the coordinates of the polyline. The array contains sequential X, Y, Z coordinates.</summary>
  /// </param>
  /// <returns />
  [DispId(67131650)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPoints([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] Points);

  [DispId(67131651)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point get_PointAtIndex([In] int Index);

  [DispId(67131651)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_PointAtIndex([In] int Index, [MarshalAs(UnmanagedType.Interface), In] Point _param2);

  /// <summary>Property that returns the number of points defining the polyline.</summary>
  [DispId(67131652)]
  int PointCount { [DispId(67131652), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that sets all of the coordinates of the polyline.</summary>
  /// <param name="Points">
  ///     <summary>Input Variant that defines the coordinates of the polyline. Valid input for this argument is an ObjectCollection of Point objects or an array of Double values that contains the X, Y, Z values of each coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67131653)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutPoints([MarshalAs(UnmanagedType.Struct), In] object Points);

  /// <summary>Creates a copy of this Polyline3d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Polyline3d object.</summary>
  /// <returns />
  [DispId(67131654)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Polyline3d Copy();
}
