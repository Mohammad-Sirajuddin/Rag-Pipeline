// Decompiled with JetBrains decompiler
// Type: Inventor.SketchEquationCurve3DProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Represents a part SketchEquationCurve3D in an assembly.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("72DDFCC0-DEBA-46D6-AA95-3B4B91E957F6")]
[ComImport]
public interface SketchEquationCurve3DProxy
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent sketch of the entity.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Sketch3D Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a collection of sketch constraints that are tied directly to this entity. This collection consists of geometric and bend constraints.</summary>
  [DispId(83936775)]
  SketchConstraints3DEnumerator Constraints3D { [DispId(83936775), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the sketch entity.</summary>
  /// <returns />
  [DispId(83936772)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Property that specifies if the object was created as the result of a derived part.</summary>
  [DispId(83936773)]
  bool HasReferenceComponent { [DispId(83936773), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that is guaranteed to enclose this object.</summary>
  [DispId(83936770)]
  Box RangeBox { [DispId(83936770), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether this entity is a reference entity or not.</summary>
  [DispId(83936771)]
  bool Reference { [DispId(83936771), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83936771), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the object this entity is dependent on. When sketch entities are created by projecting model edges or intersecting the model, the resulting entities are driven by the original model entities and cannot be modified. This property returns the model entity the sketch entity is dependent on. The Reference property indicates whether the sketch entity is driven by a model entity or not. If the sketch entity is not referencing a model entity, this property will return Nothing. This property can also return nothing even when the sketch entity is referencing a model entity in the case where the model entity has been consumed by some subsequent modeling operation.</summary>
  [DispId(83936769)]
  object ReferencedEntity { [DispId(83936769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the ReferenceComponent that resulted in the creation of this feature.</summary>
  [DispId(83936774)]
  ReferenceComponent ReferenceComponent { [DispId(83936774), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets / sets the Sketch3D Construction Property.</summary>
  [DispId(83936776)]
  bool Construction { [DispId(83936776), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83936776), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property indicating entity or entities that own this object.</summary>
  [DispId(83936777)]
  SketchEntities3DEnumerator OwnedBy { [DispId(83936777), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns an enum indicating the constraint status of the sketch entity, signifying whether it is fully constrained, over constrained, or under constrained.</summary>
  [DispId(83936778)]
  ConstraintStatusEnum ConstraintStatus { [DispId(83936778), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83936780)]
  int AssociativeID { [DispId(83936780), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83936779)]
  GeometryMoveableStatusEnum _GeometryMoveableStatus { [DispId(83936779), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Specifies whether curvature information is displayed for the curve.</summary>
  [DispId(84019457)]
  bool CurvatureDisplay { [DispId(84019457), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84019457), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the sketch point that defines the position of the end of the curve.</summary>
  [DispId(84019458)]
  SketchPoint3D EndSketchPoint { [DispId(84019458), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns all of the information that defines the equatino for this curve. To edit use the SetEquation method.</summary>
  /// <param name="CoordinateSystemType">
  ///     <summary>Enum value indicating if the coordinate system being used is Cartesian, Cylindrical, or Spherical.</summary>
  /// </param>
  /// <param name="XValueOrRadius">
  ///     <summary>Expression that defines the equation for the X value when using a Cartesian coordinate system and the radius when using a Cylindrical or Spherical coordinate system.</summary>
  /// </param>
  /// <param name="YValueOrTheta">
  ///     <summary>Expression that defines the equation for the Y value when using a Cartesian coordinate system and the theta value (or angle from the X axis) when using a Cylindrical coordinate system, and the theta value (or azimuth) for a spherical coordinate system.</summary>
  /// </param>
  /// <param name="ZValueOrPhi">
  ///     <summary>Expression that defines the equation for the Z value when using a Cartesian or Cylindrical coordinate system, and the phi value (or inclination) for a spherical coordinate system.</summary>
  /// </param>
  /// <param name="MinValue">
  ///     <summary>Parameter that defines the minimum value of “t”.  The value can be queried and edited by using the returned Parameter object.</summary>
  /// </param>
  /// <param name="MaxValue">
  ///     <summary>Parameter that defines the maximum value of “t”.  The value can be queried and edited by using the returned Parameter object.</summary>
  /// </param>
  /// <returns />
  [DispId(84019459)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEquation(
    out CoordinateSystemTypeEnum CoordinateSystemType,
    [MarshalAs(UnmanagedType.BStr)] out string XValueOrRadius,
    [MarshalAs(UnmanagedType.BStr)] out string YValueOrTheta,
    [MarshalAs(UnmanagedType.BStr)] out string ZValueOrPhi,
    [MarshalAs(UnmanagedType.Interface)] out Parameter MinValue,
    [MarshalAs(UnmanagedType.Interface)] out Parameter MaxValue);

  /// <summary>Read-only property that gets a BSplineCurve2d geometry object.&amp;nbsp;The object returned represents a 'snapshot' view of the current state of the spline.</summary>
  [DispId(84019460)]
  BSplineCurve Geometry { [DispId(84019460), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the length of the entity in centimeters.</summary>
  [DispId(84019461)]
  double Length { [DispId(84019461), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns all of the information that defines the equatino for this curve. To edit use the SetEquation method.</summary>
  /// <param name="CoordinateSystemType">
  ///     <summary>Enum value indicating if the coordinate system being used is Cartesian or Polar.</summary>
  /// </param>
  /// <param name="XValueOrRadius">
  ///     <summary>Expression that defines the equation for the X value when using a Cartesian coordinate system and the radius when using a Cylindrical or Spherical coordinate system.</summary>
  /// </param>
  /// <param name="YValueOrTheta">
  ///     <summary>Expression that defines the equation for the Y value when using a Cartesian coordinate system and the theta value (or angle from the X axis) when using a Cylindrical coordinate system, and the theta value (or azimuth) for a spherical coordinate system.</summary>
  /// </param>
  /// <param name="ZValueOrPhi">
  ///     <summary>Expression that defines the equation for the Z value when using a Cartesian or Cylindrical coordinate system, and the phi value (or inclination) for a spherical coordinate system.</summary>
  /// </param>
  /// <param name="MinValue">
  ///     <summary>Input Variant that defines the the minimum value of “t”. This can be either a numeric value or a string and is assigned to the associated parameter. If a string is input, the resulting equation must be unitless.</summary>
  /// </param>
  /// <param name="MaxValue">
  ///     <summary>Input Variant that defines the the maximum value of “t”. This can be either a numeric value or a string and is assigned to the associated parameter. If a string is input, the resulting equation must be unitless.</summary>
  /// </param>
  /// <returns />
  [DispId(84019462)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEquation(
    [In] CoordinateSystemTypeEnum CoordinateSystemType,
    [MarshalAs(UnmanagedType.BStr), In] string XValueOrRadius,
    [MarshalAs(UnmanagedType.BStr), In] string YValueOrTheta,
    [MarshalAs(UnmanagedType.BStr), In] string ZValueOrPhi,
    [MarshalAs(UnmanagedType.Struct), In] object MinValue,
    [MarshalAs(UnmanagedType.Struct), In] object MaxValue);

  /// <summary>Read-only property that gets the sketch point that defines the position of the start of the sketch spline.</summary>
  [DispId(84019463)]
  SketchPoint3D StartSketchPoint { [DispId(84019463), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  SketchEquationCurve3D NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
