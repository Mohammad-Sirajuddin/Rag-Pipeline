// Decompiled with JetBrains decompiler
// Type: Inventor.CircularPatternFeatures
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

/// <summary>The CircularPatternFeatures collection object provides access to all of the objects in a component definition and provides methods to create additional CircularPatternFeature objects.</summary>
[Guid("E2E51C17-C894-45AF-9827-988D38C283C7")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface CircularPatternFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  CircularPatternFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83909889)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CircularPatternFeature _Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [In] bool NaturalAxisDirection,
    [MarshalAs(UnmanagedType.Struct), In] object Count,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [In] bool FitWithinAngle,
    [In] bool AdjustToModel = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83909890)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CircularPatternFeature Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [In] bool NaturalAxisDirection,
    [MarshalAs(UnmanagedType.Struct), In] object Count,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [In] bool FitWithinAngle,
    [In] PatternComputeTypeEnum ComputeType = PatternComputeTypeEnum.kOptimizedCompute);

  /// <summary>Method that creates a new CircularPattern feature.</summary>
  /// <param name="Definition">
  ///     <summary>Input CircularPatternFeatureDefinition objet that defines the  CircularPatternFeature you want to create.</summary>
  /// </param>
  /// <returns />
  [DispId(83909891)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CircularPatternFeature AddByDefinition([MarshalAs(UnmanagedType.Interface), In] CircularPatternFeatureDefinition Definition);

  /// <summary>Method that creates a new CircularPatternFeatureDefinition object.</summary>
  /// <param name="ParentFeatures">
  ///     <summary>Input ObjectCollection object that contains the features or solids to be patterned. The collection could contain the various part features, sheet metal features, work planes, work axes, work points, or SurfaceBody objects. If SurfaceBody objects are supplied, the only other objects that can be in the collection are work planes, work axes, work points, and surface part features. Finish features such as fillets and chamfers may be included only if their parent feature is also included.</summary>
  /// </param>
  /// <param name="AxisEntity">
  ///     <summary>Input a linear entity that defines the rotation axis. This can be a linear Edge, a WorkAxis, a cylindrical/conical/spherical/toroidal Face (axis is used).</summary>
  /// </param>
  /// <param name="NaturalAxisDirection">
  ///     <summary>Input Boolean that indicates if the direction of the pattern is in the natural direction of the AxisEntity or reversed. A value of True indicates it is in the natural direction.</summary>
  /// </param>
  /// <param name="Count">
  ///     <summary>Input Variant that defines the number of instances in the pattern. This can be either a numeric value or a string. A parameter will be created to control this value when the feature is created. If a string is input it can be any string that can be evaluated by Inventor to result in a unitless number.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Input Variant that defines the angle of the pattern. This can be either a numeric value or a string. A parameter will be created to control this value when the feature is created. If a string is input it can be any string that can be evaluated by Inventor to result in a unitless value(document angular units will be used for it) or an angular unit value.</summary>
  /// </param>
  /// <param name="FitWithinAngle">
  ///     <summary>Optional input Boolean that defines how the count and angle are used to space the occurrences.  If this property is true then the angle specifies the total sweep made by the pattern and the occurrences are evenly spaced within the angle.  If it is false then the angle specifies the angular offset between each occurrence. This defaults to True.</summary>
  /// </param>
  /// <returns />
  [DispId(83909892)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CircularPatternFeatureDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ParentFeatures,
    [MarshalAs(UnmanagedType.IDispatch), In] object AxisEntity,
    [In] bool NaturalAxisDirection,
    [MarshalAs(UnmanagedType.Struct), In] object Count,
    [MarshalAs(UnmanagedType.Struct), In] object Angle,
    [In] bool FitWithinAngle = true);
}
