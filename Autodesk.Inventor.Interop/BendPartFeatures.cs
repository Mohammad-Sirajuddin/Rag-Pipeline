// Decompiled with JetBrains decompiler
// Type: Inventor.BendPartFeatures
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

/// <summary>The BendPartFeatures collection object provides access to existing bend part features and supports the ability to create new bend part features.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3E39E3B3-FA8E-463D-A191-6D7A7CB8E7AE")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface BendPartFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  BendPartFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new bend part feature. If the bend part feature is created successfully, a BendPartFeature object corresponding to the newly created bend part feature is returned.</summary>
  /// <param name="BendLine">
  ///     <summary>Input SketchLine object that represents the bend line.</summary>
  /// </param>
  /// <param name="BendPartType">
  ///     <summary>Input constant that indicates the type of the bend part feature. See Note 1.</summary>
  /// </param>
  /// <param name="InputOne">
  ///     <summary>Input Variant that defines the first input for the bend arc. See Note 2.</summary>
  /// </param>
  /// <param name="InputTwo">
  ///     <summary>Input Variant that defines the second input for the bend arc. See Note 3.</summary>
  /// </param>
  /// <param name="BendSide">
  ///     <summary>Input constant that indicates which side of the model to bend. See Note 4</summary>
  /// </param>
  /// <param name="BendInSketchNormalDirection">
  ///     <summary>Input boolean that indicates the bend direction. If True is specified, the model will be bent in the direction normal to the sketch on which the input bend line (sketch line) exists. If False is specified, the model will be bent in the direction opposite to the sketch normal. If no value is explicitly specified, the default value of True will be used.</summary>
  /// </param>
  /// <param name="Body">
  ///     <summary>Optional input SurfaceBody object that specifies the solid body to bend. If not specified, a default body is chosen in the case of multi solid body parts.</summary>
  /// </param>
  /// <param name="BendMinimum">
  ///     <summary>Optional Input boolean that indicates whether minimum bend should be applied. If True is specified, minium bend will be applied. If no value is explicitly specified, the default value of True will be used.</summary>
  /// </param>
  /// <returns />
  [DispId(83991809)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BendPartFeature Add(
    [MarshalAs(UnmanagedType.Interface), In] SketchLine BendLine,
    [In] BendPartTypeEnum BendPartType,
    [MarshalAs(UnmanagedType.Struct), In] object InputOne,
    [MarshalAs(UnmanagedType.Struct), In] object InputTwo,
    [In] PartFeatureExtentDirectionEnum BendSide,
    [In] bool BendInSketchNormalDirection,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Body,
    [In] bool BendMinimum = true);
}
