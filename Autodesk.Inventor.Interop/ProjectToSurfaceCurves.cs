// Decompiled with JetBrains decompiler
// Type: Inventor.ProjectToSurfaceCurves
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

/// <summary>ProjectToSurfaceCurves Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("18333378-A9BA-4E02-9480-562E1E170A26")]
[ComImport]
public interface ProjectToSurfaceCurves : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  ProjectToSurfaceCurve this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a project to surface curve.</summary>
  /// <param name="Faces">
  ///     <summary>Input ObjectCollection that specifies the faces and/or work planes to project curves to. Valid objects for this argument include Face and WorkPlane.</summary>
  /// </param>
  /// <param name="Curves">
  ///     <summary>Input ObjectCollection that specifies the curves to project.  This can be one or more 2D/3D sketch entities, the sketch entities need not to be from the same sketch.</summary>
  /// </param>
  /// <param name="ProjectionType">
  ///                 <summary>Optional input ProjectCurveToSufaceTypeEnum that specifies the projection type.
  /// If not specified this argument defaults to kProjectAlongVectorType and the PorjectDirection can be specified, and the Curves can include 2D&amp;3D sketch entities.
  /// If kProjectToClosestPointType is specified the Curves can include 2D&amp;3D sketch entities.
  /// If kWrapToFaceType is specified, the Faces should be developable faces, otherwise an error would occur. The Curves should include 2D sketch entities only.</summary>
  ///             </param>
  /// <param name="ProjectDirection">
  ///                 <summary>Optional input an object to specify the project direction. The direction is bidirectional. If not specified the normal of the sketch of first selected sketch entity is used. Valid objects are:
  /// ·	Linear Edge/WorkAxis, the direction of the edge is used.
  /// ·	Planar Face/WorkPlane, the normal of the face is used.
  /// ·	Cylindrical/conical/elliptical Face, the axis of the face is used.</summary>
  ///             </param>
  /// <returns />
  [DispId(84077057)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ProjectToSurfaceCurve Add(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Faces,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Curves,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProjectionType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProjectDirection);
}
