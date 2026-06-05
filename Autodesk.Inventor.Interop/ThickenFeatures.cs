// Decompiled with JetBrains decompiler
// Type: Inventor.ThickenFeatures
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

/// <summary>The ThickenFeatures collection object represents a collection of objects on a part.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("F59CE3B0-44CC-4FB5-9C81-7234A25DD381")]
[ComImport]
public interface ThickenFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ThickenFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(83955457)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ThickenFeature _Add(
    [MarshalAs(UnmanagedType.IDispatch), In] object Faces,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] PartFeatureOperationEnum Operation,
    [In] bool AutomaticFaceChain = false,
    [In] bool CreateVerticalSurfaces = false);

  /// <summary>Method that creates a new ThickenFeature. The new created ThickenFeature is returned.</summary>
  /// <param name="Faces">
  ///     <summary>Input object that defines the faces to thicken or faces from which to create an offset surface. This can either be a WorkSurface or a FaceCollection. If multiple faces are provided, they must be connected.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the thickness of the Thicken feature or specifies distance for the Offset feature. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document. When the output is a surface, the offset distance can be zero.</summary>
  /// </param>
  /// <param name="ExtentDirection">
  ///     <summary>Input constant that indicates which side of the input faces to thicken or offset towards. Valid input is kPositive, kNegative, or kSymmetric. kPositive defines the offset direction to be in the same direction as the normal of the input faces.</summary>
  /// </param>
  /// <param name="Operation">
  ///     <summary>Input constant that indicates the type of operation to perform. Valid \input is kJoinOperation, kCutOperation, kIntersectOperation, or kSurfaceOperation.</summary>
  /// </param>
  /// <param name="AutomaticFaceChain">
  ///     <summary>Optional input Boolean that specifies whether or not to perform chaining of tangent continuous faces. The default value is False indicating that automatic chaining will not be performed.</summary>
  /// </param>
  /// <param name="CreateVerticalSurfaces">
  ///     <summary>Optional input Boolean that specifies whether or not to create vertical or "side" faces connecting the offset faces to the original work surface. Vertical surfaces are created only at internal surface edges, not at boundary edges of surfaces. The default value is False.</summary>
  /// </param>
  /// <param name="AutomaticBlending">
  ///     <summary>Optional input Boolean that specifies whether or not to perform automatic blending or not. The default value is False.</summary>
  /// </param>
  /// <returns />
  [DispId(83955458)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ThickenFeature Add(
    [MarshalAs(UnmanagedType.IDispatch), In] object Faces,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [In] PartFeatureExtentDirectionEnum ExtentDirection,
    [In] PartFeatureOperationEnum Operation,
    [In] bool AutomaticFaceChain = false,
    [In] bool CreateVerticalSurfaces = false,
    [In] bool AutomaticBlending = false);
}
