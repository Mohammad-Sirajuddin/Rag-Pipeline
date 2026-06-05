// Decompiled with JetBrains decompiler
// Type: Inventor.RectangularPatternFeatures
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

/// <summary>The RectangularPatternFeatures object provides access to all of the objects in a component definition and provides methods to create additional RectangularPatternFeature objects.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("ADA699FB-D9E7-4879-A1A3-86D9F2C6F57F")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface RectangularPatternFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  RectangularPatternFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(83913987)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Path CreatePath([MarshalAs(UnmanagedType.IDispatch), In] object SketchCurve);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83913986)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RectangularPatternFeature _Add2(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures,
    [MarshalAs(UnmanagedType.IDispatch), In] object XDirectionEntity,
    [In] bool NaturalXDirection,
    [MarshalAs(UnmanagedType.Struct), In] object XCount,
    [MarshalAs(UnmanagedType.Struct), In] object XSpacing,
    [In] PatternSpacingTypeEnum XSpacingType = PatternSpacingTypeEnum.kDefault,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object XDirectionStartPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object YDirectionEntity,
    [In] bool NaturalYDirection = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object YCount,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object YSpacing,
    [In] PatternSpacingTypeEnum YSpacingType = PatternSpacingTypeEnum.kDefault,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object YDirectionStartPoint,
    [In] bool AdjustToModel = false,
    [In] PatternOrientationEnum OrientationMethod = PatternOrientationEnum.kIdentical);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83913988)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RectangularPatternFeature Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures,
    [MarshalAs(UnmanagedType.IDispatch), In] object XDirectionEntity,
    [In] bool NaturalXDirection,
    [MarshalAs(UnmanagedType.Struct), In] object XCount,
    [MarshalAs(UnmanagedType.Struct), In] object XSpacing,
    [In] PatternSpacingTypeEnum XSpacingType = PatternSpacingTypeEnum.kDefault,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object XDirectionStartPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object YDirectionEntity,
    [In] bool NaturalYDirection = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object YCount,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object YSpacing,
    [In] PatternSpacingTypeEnum YSpacingType = PatternSpacingTypeEnum.kDefault,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object YDirectionStartPoint,
    [In] PatternComputeTypeEnum ComputeType = PatternComputeTypeEnum.kOptimizedCompute,
    [In] PatternOrientationEnum OrientationMethod = PatternOrientationEnum.kIdentical);

  /// <summary>Method that creates a new rectangular pattern feature.</summary>
  /// <param name="Definition">
  ///     <summary>Input RectangularPatternFeatureDefinition objet that defines the  RectangularPatternFeature you want to create.</summary>
  /// </param>
  /// <returns />
  [DispId(83913989)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RectangularPatternFeature AddByDefinition([MarshalAs(UnmanagedType.Interface), In] RectangularPatternFeatureDefinition Definition);

  /// <summary>Method that creates a new RectangularPatternFeatureDefinition object.</summary>
  /// <param name="ParentFeatures">
  ///     <summary>Input ObjectCollection object that contains the features or solids to be patterned. The collection could contain the various part features, sheet metal features, work planes, work axes, work points, or SurfaceBody objects. If SurfaceBody objects are supplied, the only other objects that can be in the collection are work planes, work axes, work points, and surface part features. Finish features such as fillets and chamfers may be included only if their parent feature is also included.</summary>
  /// </param>
  /// <param name="XDirectionEntity">
  ///     <summary>Input a linear entity that defines the first direction. This can be a linear Edge, a WorkAxis, a WorkPlane (normal is used), a planar Face (normal is used), or a GeometryIntent. When input GeometryIntent the geometry can be a non-linear Edge or Path, and the intent is used to specify a point on the geometry and the tangent direction at the point of the geometry will be used as the X-direction of the pattern feature.Use the CreatePath or CreateSpecifiedPath methods on the PartFeatures object to create a Path. The path can be a combination of 2D and 3D sketch elements.</summary>
  /// </param>
  /// <param name="NaturalXDirection">
  ///     <summary>Input Boolean that indicates if the direction of the pattern is in the natural direction of the XDirectionEntity or reversed. A value of True indicates it is in the natural direction.</summary>
  /// </param>
  /// <param name="XCount">
  ///     <summary>Input Variant that defines the number of instances in the X direction. This can be either a numeric value or a string. A parameter will be created to control this value when the feature is created. If a string is input it can be any string that can be evaluated by Inventor to result in a unitless number.</summary>
  /// </param>
  /// <param name="XSpacing">
  ///     <summary>Input Variant that defines the spacing between instances in the X direction. This can be either a numeric value or a string. A parameter will be created to control this value when the feature is created. If a string is input it can be any string that can be evaluated by Inventor to result in a unitless number. This input may be left unspecified only if the XSpacingType is kFitToPathLength and if the XDirectionEntity is not a work axis.</summary>
  /// </param>
  /// <param name="XSpacingType">
  ///     <summary>Optional input PatternSpacingTypeEnum enum that indicates if the occurrences along the x direction are to be fitted within a specified distance. A value of kDefault indicates that the occurrences are to be separated by the specified distance. A value of kFitted indicates that all occurrences are to be fitted within the specified distance. A value of kFitToPathLength indicates that all occurrences are to be fitted within a distance equal to the length of the XDirectionEntity. The kFitToPathLength value is invalid in cases where the XDirectionEntity is a work axis.</summary>
  /// </param>
  /// <returns />
  [DispId(83913990)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RectangularPatternFeatureDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures,
    [MarshalAs(UnmanagedType.IDispatch), In] object XDirectionEntity,
    [In] bool NaturalXDirection,
    [MarshalAs(UnmanagedType.Struct), In] object XCount,
    [MarshalAs(UnmanagedType.Struct), In] object XSpacing,
    [In] PatternSpacingTypeEnum XSpacingType = PatternSpacingTypeEnum.kDefault);
}
