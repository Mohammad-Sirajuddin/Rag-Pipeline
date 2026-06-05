// Decompiled with JetBrains decompiler
// Type: Inventor.CoilFeatures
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

/// <summary>The CoilFeatures collection object provides access to all of the objects in a component definition and provides methods to create additional CoilFeature objects.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("2C30965F-FD0D-4D6E-AC98-797F2F0E2DEB")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface CoilFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  CoilFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new CoilFeature whose extent is defined by specifying the pitch and number of revolutions. The new CoilFeature is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input object used to define the shape of the coil.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input linear entity that defines the axis of the revolution. Valid input is either a sketch line or work axis. The axis entity must not intersect the input profile.</summary>
  /// </param>
  /// <param name="Pitch">
  ///     <summary>Input Variant that defines the pitch of the coil feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Revolution">
  ///     <summary>Input Variant that defines the number of revolutions of the coil feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, it is unitless. If a string is input it must resolve to a unitless value.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, kSurfaceOperation.</summary>
  /// </param>
  /// <param name="AxisDirectionReversed">
  ///     <summary>Optional input Boolean that indicates a reversal of axis direction. The default is False, which means the axis direction will be in the same direction as the natural direction of the input axis entity.</summary>
  /// </param>
  /// <param name="ClockwiseRotation">
  ///     <summary>Optional input Boolean that defines whether the rotation of the coil is clockwise or counter-clockwise. The default is False, indicating counter-clockwise rotation.</summary>
  /// </param>
  /// <param name="TaperAngle">
  ///     <summary>Optional input Variant that defines the taper angle of the coil feature. If this argument is not supplied it defaults to zero. It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="FlatStartType">
  ///     <summary>Optional input Boolean that indicates the coil end type. The default is False indicating a natural end type. True indicates a flat start type.</summary>
  /// </param>
  /// <param name="StartTransitionAngle">
  ///     <summary>Optional input Variant that defines the transition angle for the coil's end. This argument is used only if the FlatStartType argument is True, otherwise it is ignored. The default value for this argument is p/2 (90 degrees). It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="StartFlatAngle">
  ///     <summary>Optional input Variant that defines the flat angle for the coil's end. This argument is used only if FlatStartType is True, otherwise it is ignored. The default value for this argument is p/2 (90 degrees). It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="FlatEndType">
  ///     <summary>Optional input Boolean that indicates the coil end type. The default is False indicating a natural end type. True indicates a flat end type.</summary>
  /// </param>
  /// <param name="EndTransitionAngle">
  ///     <summary>Optional input Variant that defines the transition angle for the coil's end. This argument is used only if FlatEndType is True, otherwise it is ignored. The default value for this argument is p/2 (90 degrees). It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="EndFlatAngle">
  ///     <summary>Optional input variant that defines the flat angle for the coil's end. This argument is used only if FlatEndType is True, otherwise it is ignored. The default value for this argument is p/2 (90 degrees). It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83910401)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CoilFeature AddByPitchAndRevolution(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [MarshalAs(UnmanagedType.Struct), In] object Pitch,
    [MarshalAs(UnmanagedType.Struct), In] object Revolution,
    [In] PartFeatureOperationEnum Operation,
    [In] bool AxisDirectionReversed = false,
    [In] bool ClockwiseRotation = false,
    [MarshalAs(UnmanagedType.Struct), In] object TaperAngle = 0.0f,
    [In] bool FlatStartType = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StartTransitionAngle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StartFlatAngle,
    [In] bool FlatEndType = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EndTransitionAngle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EndFlatAngle);

  /// <summary>Method that creates a new CoilFeature whose extent is defined by specifying the number of revolutions and the total height. The new CoilFeature is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input object used to define the shape of the coil.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input linear entity that defines the axis of the revolution. Valid input is either a sketch line or work axis. The axis entity must not intersect the input profile.</summary>
  /// </param>
  /// <param name="Revolution">
  ///     <summary>Input Variant that defines the number of revolutions of the coil feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, it is unitless. If a string is input it must resolve to a unitless value.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Input Variant that defines the height of the coil feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, kSurfaceOperation.</summary>
  /// </param>
  /// <param name="AxisDirectionReversed">
  ///     <summary>Optional input Boolean that indicates a reversal of axis direction. The default is False, which means the axis direction will be in the same direction as the natural direction of the input axis entity.</summary>
  /// </param>
  /// <param name="ClockwiseRotation">
  ///     <summary>Optional input Boolean that defines whether the rotation of the coil is clockwise or counter-clockwise. The default is False, indicating counter-clockwise rotation.</summary>
  /// </param>
  /// <param name="TaperAngle">
  ///     <summary>Optional input Variant that defines the taper angle of the coil feature. If this argument is not supplied it defaults to zero. It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="FlatStartType">
  ///     <summary>Optional input Boolean that indicates the coil's end type. The default is False indicating a natural end type. True indicates a flat start type.</summary>
  /// </param>
  /// <param name="StartTransitionAngle">
  ///     <summary>Optional input Variant that defines the transition angle for the coil's end. This argument is used only if FlatStartType is True, otherwise it is ignored. The default value for this argument is p/2 (90 degrees). It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="StartFlatAngle">
  ///     <summary>Optional input Variant that defines the flat angle for the coil's end. This argument is used only if FlatStartType is True, otherwise it is ignored. The default value for this argument is p/2 (90 degrees). It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="FlatEndType">
  ///     <summary>Optional input Boolean that indicates the coil's end type. The default is False indicating a natural end type. True indicates a flat end type.</summary>
  /// </param>
  /// <param name="EndTransitionAngle">
  ///     <summary>Optional input Variant that defines the transition angle for the coil's end. This argument is used only if FlatEndType is True, otherwise it is ignored. The default value for this argument is p/2 (90 degrees). It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="EndFlatAngle">
  ///     <summary>Optional input Variant that defines the flat angle for the coil's end. This argument is used only if FlatEndType is True, otherwise it is ignored. The default value for this argument is p/2 (90 degrees). It can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83910402)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CoilFeature AddByRevolutionAndHeight(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [MarshalAs(UnmanagedType.Struct), In] object Revolution,
    [MarshalAs(UnmanagedType.Struct), In] object Height,
    [In] PartFeatureOperationEnum Operation,
    [In] bool AxisDirectionReversed = false,
    [In] bool ClockwiseRotation = false,
    [MarshalAs(UnmanagedType.Struct), In] object TaperAngle = 0.0f,
    [In] bool FlatStartType = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StartTransitionAngle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StartFlatAngle,
    [In] bool FlatEndType = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EndTransitionAngle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EndFlatAngle);

  /// <summary>Method that creates a new CoilFeature whose extent is defined by specifying pitch and total height. The new CoilFeature is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input object used to define the shape of the coil.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input linear entity that defines the axis of the revolution. Valid input is either a sketch line or work axis. The axis entity must not intersect the input profile.</summary>
  /// </param>
  /// <param name="Pitch">
  ///     <summary>Input Variant that defines the pitch of the coil feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Input Variant that defines the height of the coil feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, kSurfaceOperation.</summary>
  /// </param>
  /// <param name="AxisDirectionReversed">
  ///     <summary>Optional input Boolean that indicates a reversal of axis direction. The default is False, which means the axis direction will be in the same direction as the natural direction of the input axis entity.</summary>
  /// </param>
  /// <param name="ClockwiseRotation">
  ///     <summary>Optional input Boolean that defines whether the rotation of the coil is clockwise or counter-clockwise. The default is False, indicating counter-clockwise rotation.</summary>
  /// </param>
  /// <param name="TaperAngle">
  ///     <summary>Optional input Variant that defines the taper angle of the coil feature. If not supplied it defaults to zero. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="FlatStartType">
  ///     <summary>Optional input Boolean that indicates the coil end type. The default is False indicating a natural end type. True indicates a flat start type.</summary>
  /// </param>
  /// <param name="StartTransitionAngle">
  ///     <summary>Optional input Variant that defines the transition angle for the coil's end. This is used only if FlatStartType is True, otherwise this argument is ignored. The default value for this argument is p/2 (90 degrees). This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="StartFlatAngle">
  ///     <summary>Optional input Variant that defines the flat angle for the coil's end. This is used only if FlatStartType is True, otherwise this argument is ignored. The default value for this argument is p/2 (90 degrees). This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="FlatEndType">
  ///     <summary>Optional input Boolean that indicates the coil's end type. The default is False, indicating a natural end type. True indicates a flat end type.</summary>
  /// </param>
  /// <param name="EndTransitionAngle">
  ///     <summary>Optional input Variant that defines the transition angle for the coil's end. This is used only if FlatEndType is True, otherwise this argument is ignored. The default value for this argument is p/2 (90 degrees). This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <param name="EndFlatAngle">
  ///     <summary>Optional input Variant that defines the flat angle for the coil's end. This is used only if FlatEndType is True. The default value for this argument is p/2 (90 degrees). This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are radians. If a string is input, the units can be specified as part of the string or it will default to the current angle units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83910403)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CoilFeature AddByPitchAndHeight(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [MarshalAs(UnmanagedType.Struct), In] object Pitch,
    [MarshalAs(UnmanagedType.Struct), In] object Height,
    [In] PartFeatureOperationEnum Operation,
    [In] bool AxisDirectionReversed = false,
    [In] bool ClockwiseRotation = false,
    [MarshalAs(UnmanagedType.Struct), In] object TaperAngle = 0.0f,
    [In] bool FlatStartType = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StartTransitionAngle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StartFlatAngle,
    [In] bool FlatEndType = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EndTransitionAngle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EndFlatAngle);

  /// <summary>Method that creates a new CoilFeature that sweeps a specified angle. The new CoilFeature is returned.</summary>
  /// <param name="Profile">
  ///     <summary>Input object used to define the shape of the coil.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input linear entity that defines the axis of the revolution. Valid input is either a sketch line or work axis. The axis entity must not intersect the input profile.</summary>
  /// </param>
  /// <param name="Pitch">
  ///     <summary>Input Variant that defines the pitch of the coil feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Revolution">
  ///     <summary>Input Variant that defines the number of revolutions of the coil feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, it is unitless. If a string is input it must resolve to a unitless value.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid input is kJoinOperation, kCutOperation, kIntersectOperation, kSurfaceOperation.</summary>
  /// </param>
  /// <param name="AxisDirectionReversed">
  ///     <summary>Optional input Boolean that indicates a reversal of axis direction. The default is False, which means the axis direction will be in the same direction as the natural direction of the input axis entity.</summary>
  /// </param>
  /// <param name="ClockwiseRotation">
  ///     <summary>Optional input Boolean that defines whether the rotation of the coil is clockwise or counter-clockwise. The default is False, indicating counter-clockwise rotation.</summary>
  /// </param>
  /// <returns />
  [DispId(83910404)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CoilFeature AddSpiral(
    [MarshalAs(UnmanagedType.Interface), In] Profile Profile,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [MarshalAs(UnmanagedType.Struct), In] object Pitch,
    [MarshalAs(UnmanagedType.Struct), In] object Revolution,
    [In] PartFeatureOperationEnum Operation,
    [In] bool AxisDirectionReversed = false,
    [In] bool ClockwiseRotation = false);
}
