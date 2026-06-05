// Decompiled with JetBrains decompiler
// Type: Inventor.SilhouetteCurves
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

/// <summary>SilhouetteCurves Collection Object.</summary>
[Guid("B4F71C8B-BC8D-47F1-A327-9275F5FB443D")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SilhouetteCurves : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  SilhouetteCurve this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(84013057)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SilhouetteCurve Add(
    [MarshalAs(UnmanagedType.IDispatch), In] object FacesOrBody,
    [MarshalAs(UnmanagedType.IDispatch), In] object DirectionEntity,
    [In] bool IncludeCoincidentSilhouettes);

  /// <summary>Method that creates a silhouette curve.</summary>
  /// <param name="Body">
  ///     <summary>Input SurfaceBody that defines the surfaces to project the silhouette curve from.</summary>
  /// </param>
  /// <param name="DirectionEntity">
  ///     <summary>Input entity that defines the direction used to calculate the silhouette curve.  Valid input is a planar face or work plane (the normal of the face or work plane is used), a cylindrical/conical face (the axis is used), a work axis, or a linear edge.</summary>
  /// </param>
  /// <param name="ExcludedFaces">
  ///     <summary>Optional input FaceCollection that specifies the faces that are excluded in the silhouette curve projection.</summary>
  /// </param>
  /// <param name="ExcludeStraightFaces">
  ///     <summary>Optional input Boolean that specifies whether to exclude the faces that are perpendicular to the project direction from the silhouette curve projection.</summary>
  /// </param>
  /// <param name="ExcludeInteralFaces">
  ///     <summary>Optional input Boolean that specifies whether to exclude the internal faces from the silhouette curve projection.</summary>
  /// </param>
  /// <returns />
  [DispId(84013058)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SilhouetteCurve AddSilhouette(
    [MarshalAs(UnmanagedType.Interface), In] SurfaceBody Body,
    [MarshalAs(UnmanagedType.IDispatch), In] object DirectionEntity,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ExcludedFaces,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ExcludeStraightFaces,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ExcludeInteralFaces);
}
