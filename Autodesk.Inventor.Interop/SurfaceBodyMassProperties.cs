// Decompiled with JetBrains decompiler
// Type: Inventor.SurfaceBodyMassProperties
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The SurfaceBodyMassProperties for the SurfaceBody object.</summary>
[Guid("DC3A0648-B908-4C1D-8F73-CB74DB67B3E1")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SurfaceBodyMassProperties
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  SurfaceBody Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the area of the surface body in database units.</summary>
  [DispId(50469377)]
  double Area { [DispId(50469377), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the center of mass.</summary>
  [DispId(50469378)]
  Point CenterOfMass { [DispId(50469378), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the mass of the surface body in database units.</summary>
  [DispId(50469379)]
  double Mass { [DispId(50469379), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the volume of the surface body in database units.</summary>
  [DispId(50469380)]
  double Volume { [DispId(50469380), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that gets the moments of inertia about the principal axis.</summary>
  /// <param name="I1">
  ///     <summary>Output Double that specifies the first moment of inertia.</summary>
  /// </param>
  /// <param name="I2">
  ///     <summary>Output Double that specifies the second moment of inertia</summary>
  /// </param>
  /// <param name="I3">
  ///     <summary>Output Double that specifies the third moment of inertia</summary>
  /// </param>
  /// <param name="OverriddenMass">
  ///     <summary>Optional input Double that specifies the overridden mass in kilograms to calculate the moment of inertia. If this is not specified the calculated mass of the body will be used.</summary>
  /// </param>
  /// <returns />
  [DispId(50469381)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PrincipalMomentsOfInertia(
    out double I1,
    out double I2,
    out double I3,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object OverriddenMass);

  /// <summary>Method that gets the moments of inertia about the reference axis with the center of gravity as origin.</summary>
  /// <param name="Ixx">
  ///     <summary>Output Double that returns the XX partial moment.</summary>
  /// </param>
  /// <param name="Iyy">
  ///     <summary>Output Double that returns the YY partial moment.</summary>
  /// </param>
  /// <param name="Izz">
  ///     <summary>Output Double that returns the ZZ partial moment.</summary>
  /// </param>
  /// <param name="Ixy">
  ///     <summary>Output Double that returns the XY partial moment.</summary>
  /// </param>
  /// <param name="Iyz">
  ///     <summary>Output Double that returns the YZ partial moment.</summary>
  /// </param>
  /// <param name="Ixz">
  ///     <summary>Output Double that returns the XZ partial moment.</summary>
  /// </param>
  /// <param name="OverriddenMass">
  ///     <summary>Optional input Double that specifies the overridden mass in kilograms to calculate the moment of inertia. If this is not specified the calculated mass of the body will be used.</summary>
  /// </param>
  /// <returns />
  [DispId(50469382)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void XYZMomentsOfInertia(
    out double Ixx,
    out double Iyy,
    out double Izz,
    out double Ixy,
    out double Iyz,
    out double Ixz,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object OverriddenMass);
}
