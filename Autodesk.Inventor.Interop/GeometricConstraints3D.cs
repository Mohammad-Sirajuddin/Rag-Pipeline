// Decompiled with JetBrains decompiler
// Type: Inventor.GeometricConstraints3D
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

/// <summary>The GeometricConstraints3D object provides access to all the geometric sketch constraints ( objects) in a 3D sketch and provides methods to create additional geometric sketch constraints.</summary>
[Guid("85A24FF2-F0E9-4BC4-9A69-34F8C683B41A")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface GeometricConstraints3D : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  GeometricConstraint3D this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that creates a new tangent constraint. This method will fail if the constraint overconstrains the sketch or if the two input entities do not share at least one common sketch point. In creating the constraint, the method attempts to match the existing orientation between the two curves. If the dot product of the direction vectors for the curves at the tangent point is greater than 0.0 the options for the tangent constraint is set to be outward. That means that if you look at the curves and ignore the parameterization, the curves will be going in opposite directions.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch object.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch or edge object.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Optional input object that specifies where the tangency should be applied in the case where the input entities share two sketch points.</summary>
  /// </param>
  /// <returns />
  [DispId(83941377)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TangentConstraint3D AddTangent([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D EntityOne, [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo, [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityPoint);

  /// <summary>Method that creates a new collinear constraint between the two input objects. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Object that specifies the first entity to be constrained.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Object that specifies the second entity to be constrained.</summary>
  /// </param>
  /// <param name="Reserved1">
  ///     <summary>This argument is reserved for future use and is currently ignored.</summary>
  /// </param>
  /// <param name="Reserved2">
  ///     <summary>This argument is reserved for future use and is currently ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(83941378)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CollinearConstraint3D AddCollinear(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool Reserved1 = true,
    [In] bool Reserved2 = true);

  /// <summary>Method that creates a new ground constraint on the input sketch entity. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="Entity">
  ///     <summary>SketchEntity3D object that specifies the entity to ground.</summary>
  /// </param>
  /// <returns />
  [DispId(83941379)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GroundConstraint3D AddGround([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D Entity);

  /// <summary>Method that creates a new parallel constraint between the two input entities. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Object that specifies the first entity to be constrained.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Object that specifies the second entity to be constrained.</summary>
  /// </param>
  /// <param name="Reserved1">
  ///     <summary>This argument is reserved for future use and is currently ignored.</summary>
  /// </param>
  /// <param name="Reserved2">
  ///     <summary>This argument is reserved for future use and is currently ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(83941380)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParallelConstraint3D AddParallel(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool Reserved1 = true,
    [In] bool Reserved2 = true);

  /// <summary>Method that creates a new perpendicular constraint between the two input entities. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Object that specifies the first entity to be constrained.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Object that specifies the second entity to be constrained.</summary>
  /// </param>
  /// <param name="Reserved1">
  ///     <summary>This argument is reserved for future use and is currently ignored.</summary>
  /// </param>
  /// <param name="Reserved2">
  ///     <summary>This argument is reserved for future use and is currently ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(83941381)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PerpendicularConstraint3D AddPerpendicular(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] bool Reserved1 = true,
    [In] bool Reserved2 = true);

  /// <summary>Method that creates a new custom constraint on the input sketch entity.</summary>
  /// <param name="Entity">
  ///     <summary>SketchEntity3D object that specifies the entity to which the custom constraint needs to be applied.</summary>
  /// </param>
  /// <param name="ClientId">
  ///     <summary>String that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}".</summary>
  /// </param>
  /// <returns />
  [DispId(83941382)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CustomConstraint3D AddCustom([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D Entity, [MarshalAs(UnmanagedType.BStr), In] string ClientId);

  /// <summary>Method that creates a new smooth (G2-continuous) constraint. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <param name="ProximityPoint">
  ///     <summary>Optional input Point object that specifies which ends of the curves to make smooth in case there are multiple connections.</summary>
  /// </param>
  /// <returns />
  [DispId(83941383)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SmoothConstraint3D AddSmooth(
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity3D EntityOne,
    [MarshalAs(UnmanagedType.Interface), In] SketchEntity3D EntityTwo,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityPoint);

  /// <summary>Method that creates a new coincident constraint between two entities. One of the input entities must be a sketch point. The other entity can be any other type of sketch entity (but not a sketch point). Placing a coincident constraint between two points will fail. Use the ConnectTo method on the SketchPoint3D object to merge two points. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="EntityOne">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input sketch entity.</summary>
  /// </param>
  /// <returns />
  [DispId(83941384)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CoincidentConstraint3D AddCoincident([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D EntityOne, [MarshalAs(UnmanagedType.Interface), In] SketchEntity3D EntityTwo);

  /// <summary>Method that creates a new midpoint constraint between the input point and the midpoint of the line. This causes the input sketch point to be positioned at the midpoint of the \input line. This method will fail if the constraint overconstrains the sketch.</summary>
  /// <param name="Point">
  ///     <summary>Input SketchPoint3D object.</summary>
  /// </param>
  /// <param name="Line">
  ///     <summary>Input SketchLine3D object.</summary>
  /// </param>
  /// <returns />
  [DispId(83941385)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MidpointConstraint3D AddMidpoint([MarshalAs(UnmanagedType.Interface), In] SketchPoint3D Point, [MarshalAs(UnmanagedType.Interface), In] SketchLine3D Line);

  /// <summary>Creates a new parallel constraint between the input entity and X-axis.</summary>
  /// <param name="Line">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83941386)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParallelToXAxisConstraint3D AddParallelToXAxis([MarshalAs(UnmanagedType.Interface), In] SketchLine3D Line);

  /// <summary>Creates a new parallel constraint between the input entity and Y-axis.</summary>
  /// <param name="Line">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83941387)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParallelToYAxisConstraint3D AddParallelToYAxis([MarshalAs(UnmanagedType.Interface), In] SketchLine3D Line);

  /// <summary>Creates a new parallel constraint between the input entity and Z-axis.</summary>
  /// <param name="Line">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83941388)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParallelToZAxisConstraint3D AddParallelToZAxis([MarshalAs(UnmanagedType.Interface), In] SketchLine3D Line);

  /// <summary>Creates a new parallel constraint between the input entity and XY-plane.</summary>
  /// <param name="Entity">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83941389)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParallelToXYPlaneConstraint3D AddParallelToXYPlane([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D Entity);

  /// <summary>Creates a new parallel constraint between the input entity and YZ-plane.</summary>
  /// <param name="Entity">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83941390)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParallelToYZPlaneConstraint3D AddParallelToYZPlane([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D Entity);

  /// <summary>Creates a new parallel constraint between the input entity and XZ-plane.</summary>
  /// <param name="Entity">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83941391)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ParallelToXZPlaneConstraint3D AddParallelToXZPlane([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D Entity);

  /// <summary>Creates a new equal constraint between the input entities.</summary>
  /// <param name="EntityOne">
  ///     <summary />
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83941392)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EqualConstraint3D AddEqual([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D EntityOne, [MarshalAs(UnmanagedType.Interface), In] SketchEntity3D EntityTwo);

  /// <summary>Creates a new on face constraint between the input entity and face.</summary>
  /// <param name="Entity">
  ///     <summary />
  /// </param>
  /// <param name="Face">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83941393)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  OnFaceConstraint3D AddOnFace([MarshalAs(UnmanagedType.Interface), In] SketchEntity3D Entity, [MarshalAs(UnmanagedType.IDispatch), In] object Face);
}
