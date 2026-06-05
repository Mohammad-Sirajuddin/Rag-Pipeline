// Decompiled with JetBrains decompiler
// Type: Inventor.RevolveFeatures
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

/// <summary>The RevolveFeatures collection object provides access to all of the objects in a component definition and provides methods to create additional RevolveFeatures.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("8EB2E33C-2CF3-41E6-9B08-C0C0D15DF5EE")]
[ComImport]
public interface RevolveFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  RevolveFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(83914497)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevolveFeature _AddFull(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Interface), In] SketchLine AxisEntity,
    [In] PartFeatureOperationEnum Operation);

  [DispId(83914498)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevolveFeature _AddByAngle(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.Interface), In] SketchLine AxisEntity,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] PartFeatureOperationEnum Operation);

  /// <summary>Method that creates a new RevolveFeature that is a full 360-degree sweep. The new RevolveFeature is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input Profile object used to define the shape of the revolution. If the AsSolid argument is True, then the input profile must have closed paths. Open paths are valid when creating surfaces.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input linear entity that defines the axis of the revolution. This must be a sketch line in the same sketch that was used to generate the profile.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, or kSurfaceOperation.</summary>
  /// </param>
  /// <returns />
  [DispId(83914499)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevolveFeature AddFull([MarshalAs(UnmanagedType.Interface), In] Profile Profile, [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity, [In] PartFeatureOperationEnum Operation);

  /// <summary>Method that creates a new RevolveFeature that sweeps a specified angle. The new RevolveFeature is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input Profile object used to define the shape of the revolution. If the AsSolid argument is True, then the input profile must have closed paths. Open paths are valid when creating surfaces.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input linear entity that defines the axis of the revolution. This can either be a sketch line in the same sketch that was used to generate the profile or a WorkAxis object.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the sweep angle of the revolution. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude toward. Valid input is kPositive, kNegative, or kSymmetric. kPositive defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, or kSurfaceOperation</summary>
  /// </param>
  /// <returns />
  [DispId(83914500)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevolveFeature AddByAngle(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] PartFeatureOperationEnum Operation);

  /// <summary>Method that creates a new RevolveFeature using 'from and to face' extents. The new RevolveFeature is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input Profile object used to define the shape of the revolution. If the Operation argument is anything except kSurfaceOperation, then the input profile must have closed paths. Open paths are valid when creating surfaces.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input linear entity that defines the axis of the revolution. This can either be a sketch line in the same sketch that was used to generate the profile or a WorkAxis object.</summary>
  /// </param>
  /// <param name="FromFace">
  ///     <summary>Input Object that defines the 'from face'. This can be either a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendFromFace">
  ///     <summary>Input Boolean that defines whether the 'from face' should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face'. This can be either a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards. Valid input is kPositiveExtentDirection or kNegativeExtentDirection. kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="MinimumSolution">
  ///     <summary>Input Boolean that defines whether the feature terminates on the nearest valid face when there are multiple options for valid termination faces.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, kSurfaceOperation.</summary>
  /// </param>
  /// <returns />
  [DispId(83914501)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevolveFeature AddByFromToExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [MarshalAs(UnmanagedType.IDispatch), In] object FromFace,
    [In] bool ExtendFromFace,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] bool MinimumSolution,
    [In] PartFeatureOperationEnum Operation);

  /// <summary>Method that creates a new RevolveFeature using 'to face' extents. The new RevolveFeature is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input Profile object used to define the shape of the revolution. If the Operation argument is anything except kSurfaceOperation, then the input profile must have closed paths. Open paths are valid when creating surfaces.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input linear entity that defines the axis of the revolution. This can either be a sketch line in the same sketch that was used to generate the profile or a WorkAxis object.</summary>
  /// </param>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face'. This can be either a Face or WorkPlane object.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards. Valid input is kPositiveExtentDirection, kNegativeExtentDirection or kSymmetricExtentDirection. kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="MinimumSolution">
  ///     <summary>Input Boolean that defines whether the feature terminates on the nearest valid face when there are multiple options for valid termination faces.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, kSurfaceOperation.</summary>
  /// </param>
  /// <returns />
  [DispId(83914502)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevolveFeature AddByToFaceExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [MarshalAs(UnmanagedType.IDispatch), In] object ToFace,
    [In] bool ExtendToFace,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] bool MinimumSolution,
    [In] PartFeatureOperationEnum Operation);

  /// <summary>Method that creates a new RevolveFeature using 'to next' extents. The new RevolveFeature is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input Profile object used to define the shape of the revolution. If the Operation argument is anything except kSurfaceOperation, then the input profile must have closed paths. Open paths are valid when creating surfaces.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input linear entity that defines the axis of the revolution. This can either be a sketch line in the same sketch that was used to generate the profile or a WorkAxis object.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the sketch plane to extrude towards. Valid input is kPositiveExtentDirection or kNegativeExtentDirection. kPositiveExtentDirection defines the offset direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <param name="Terminator">
  ///     <summary>Input SurfaceBody object that specifies the solid or the surface on which to terminate the revolution.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, kSurfaceOperation.</summary>
  /// </param>
  /// <returns />
  [DispId(83914503)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevolveFeature AddByToNextExtent(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody Terminator,
    [In] PartFeatureOperationEnum Operation);
}
