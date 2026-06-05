// Decompiled with JetBrains decompiler
// Type: Inventor.Polyline2d
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Polyline2d object is a mathematical utility object that represents a set of connected line segments in a two dimension space. It is a transient object that is never shown graphically or saved in the Inventor document.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("2A1047EF-0B48-413B-92FD-6CA45A488DA6")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface Polyline2d
{
  /// <summary>Property that returns an evaluator object for the curve. The evaluator supports general curve evaluation functions.</summary>
  [DispId(67131905)]
  Curve2dEvaluator Evaluator { [DispId(67131905), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns the points defining the shape of the polyline.</summary>
  /// <param name="Points">
  ///     <summary>Output array of Doubles that contains the coordinates of the polyline. The array contains sequential X, Y coordinates.</summary>
  /// </param>
  /// <returns />
  [DispId(67131906)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPoints([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] Points);

  [DispId(67131907)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d get_PointAtIndex([In] int Index);

  [DispId(67131907)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_PointAtIndex([In] int Index, [MarshalAs(UnmanagedType.Interface)] Point2d _param2);

  /// <summary>Property that returns the number of points defining the polyline.</summary>
  [DispId(67131908)]
  int PointCount { [DispId(67131908), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that sets all of the coordinates of the polyline.</summary>
  /// <param name="Points">
  ///     <summary>Input Variant that defines the coordinates of the polyline. Valid input for this argument is an ObjectCollection of Point objects or an array of Double values that contains the X, Y values of each coordinate.</summary>
  /// </param>
  /// <returns />
  [DispId(67131909)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutPoints([MarshalAs(UnmanagedType.Struct), In] object Points);

  /// <summary>Creates a copy of this Polyline2d object.&amp;nbsp;The result is entirely independent and can be edited without affecting the original Polyline2d object.</summary>
  /// <returns />
  [DispId(67131910)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Polyline2d Copy();
}
