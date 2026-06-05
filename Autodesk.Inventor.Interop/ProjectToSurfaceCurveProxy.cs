// Decompiled with JetBrains decompiler
// Type: Inventor.ProjectToSurfaceCurveProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ProjectToSurfaceCurveProxy Object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("5910DAB1-E178-40DD-980C-A00715C735D4")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ProjectToSurfaceCurveProxy
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the Attribute Sets collection on this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that breaks the link between the project to surface curve and the model. This breaks the associativity to the model, allowing you to edit the individual sketch entities.</summary>
  /// <returns />
  [DispId(84077313)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void BreakLink();

  /// <summary>Method that deletes the project to surface curve. This will delete all of the related sketch entities.</summary>
  /// <returns />
  [DispId(84077314)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that edits all of the inputs used to compute the project to surface curve. This method is more efficient than setting each of the individual properties since this will result in a single compute rather than computing after each property edit.</summary>
  /// <param name="Faces">
  ///     <summary>Input ObjectCollection that specifies the faces and/or work planes to project curves to. Valid objects for this argument include Face and WorkPlane.</summary>
  /// </param>
  /// <param name="Curves">
  ///     <summary>Input ObjectCollection that specifies the curves to project.  This can be one or more 2D/3D sketch entities, the sketch entities need not to be from the same sketch.</summary>
  /// </param>
  /// <param name="ProjectionType">
  ///     <summary>Optional input ProjectCurveToSufaceTypeEnum that specifies the projection type.  If not specified this argument defaults to kProjectAlongVectorType and the PorjectDirection can be specified, and the Curves can include 2D&amp;3D sketch entities. If kProjectToClosestPointType is specified the Curves can include 2D&amp;3D sketch entities. If kWrapToFaceType is specified, the Faces should be developable faces, otherwise an error would occur. The Curves should include 2D sketch entities only.</summary>
  /// </param>
  /// <param name="ProjectDirection">
  ///                 <summary>Optional input an object to specify the project direction. The direction is bidirectional. This is ignored if the ProjectionType is not specified as kProjectAlongVectorType. If not specified the normal of the sketch of first selected sketch curve is used. Valid objects are:
  /// ·	Linear Edge/WorkAxis, the direction of the edge is used.
  /// ·	Planar Face/WorkPlane, the normal of the face is used.
  /// ·	Cylindrical/conical/elliptical Face, the axis of the face is used.</summary>
  ///             </param>
  /// <returns />
  [DispId(84077315)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ProjectToSurfaceCurve Edit(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Faces,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection Curves,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProjectionType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ProjectDirection);

  /// <summary>Read-write property that defines the surfaces to project sketch curves to. The collection can contain Face and WorkPlane objects.</summary>
  [DispId(84077316)]
  ObjectCollection Faces { [DispId(84077316), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84077316), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the sketch curves to project. Valid objects are 2D&amp;3D sketch entities.</summary>
  [DispId(84077317)]
  ObjectCollection Curves { [DispId(84077317), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84077317), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that defines the projection type for project to surface curve. Set this from other value to kProjectAlongVectorType will fail, the Edit function can be used to change the ProjectionType and ProjectDirection.</summary>
  [DispId(84077318)]
  ProjectCurveToSurfaceTypeEnum ProjectionType { [DispId(84077318), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84077318), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that defines the project direction. The direction is bidirectional. If the ProjectionType is not kProjectAlongVectorType setting this property will fail. If the ProjectionType is kProjectAlongVectorType, set this to Nothing to use the norma.</summary>
  [DispId(84077319)]
  object ProjectDirection { [DispId(84077319), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(84077319), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Generate the sequence of bytes, called this object's reference key, which can be held onto beyond document edits and which will allow the caller to be bound back to the live object.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Optional input Long that specifies the key context to use when creating the reference key.  Although this argument is optional, you must currently always provide a valid key context.  A key context is created using the CreateKeyContext method of the ReferenceKeyManager object.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Property that gets and sets name of the project to surface curve. When setting this property, the name must be unique with respect to all other project to surface curves in the document. If the name is not unique an error will occur.</summary>
  [DispId(84077320)]
  string Name { [DispId(84077320), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(84077320), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Sketch3D Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns a collection of sketch entities that belong to the project to surface curve. The sketch entities returned by this property cannot be edited or deleted because they are associated with the project to surface curve in the model. T.</summary>
  [DispId(84077321)]
  SketchEntities3DEnumerator SketchEntities { [DispId(84077321), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Use F1 key to display help topic.</summary>
  [DispId(67114033)]
  ProjectToSurfaceCurve NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Use F1 key to display help topic.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
