// Decompiled with JetBrains decompiler
// Type: Inventor.SketchEquationCurveProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary />
[Guid("70180CA4-8BB6-4D2A-B750-E7A17EF35B99")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SketchEquationCurveProxy
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent sketch of the entity.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Sketch Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the object this entity is dependent on. When sketch entities are created by projecting model edges or intersecting the model, the resulting entities are driven by the original model entities and cannot be modified.</summary>
  [DispId(83907329)]
  object ReferencedEntity { [DispId(83907329), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns a Box2D object which contains the lower-left and upper-right corners of a rectangle that is guaranteed to enclose this object.</summary>
  [DispId(83907330)]
  Box2d RangeBox { [DispId(83907330), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a collection of sketch constraints that are tied directly to this entity. This collection consists of both geometric and dimension constraints.</summary>
  [DispId(83907331)]
  SketchConstraintsEnumerator Constraints { [DispId(83907331), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether this entity is a reference entity or not. It is only valid to set this property to False.</summary>
  [DispId(83907332)]
  bool Reference { [DispId(83907332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83907332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the entity behaves as a construction entity or not.</summary>
  [DispId(83907333)]
  bool Construction { [DispId(83907333), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83907333), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes the sketch entity. This method will fail in the case where this object was created as a result of a derived part. The HasReferenceComponent property can be used to determine when this is the case.</summary>
  /// <returns />
  [DispId(83907335)]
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
  [DispId(83907336)]
  bool HasReferenceComponent { [DispId(83907336), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the ReferenceComponent that resulted in the creation of this feature.</summary>
  [DispId(83907337)]
  ReferenceComponent ReferenceComponent { [DispId(83907337), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether specific user actions are blocked on this sketch geometry.</summary>
  [DispId(83907338)]
  ActionTypeEnum DisabledActionTypes { [DispId(83907338), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83907338), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the constraint status of the sketch.&amp;nbsp;Possible return values are kFullyConstrainedConstraintStatus, kOverConstrainedConstraintStatus, kUnderConstrainedConstraintStatus, and kUnknownConstraintStatus.</summary>
  [DispId(83907339)]
  ConstraintStatusEnum ConstraintStatus { [DispId(83907339), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the layer applied to this sketch entity.</summary>
  [DispId(83907340)]
  Layer Layer { [DispId(83907340), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83907340), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(83907341)]
  GeometryMoveableStatusEnum _GeometryMoveableStatus { [DispId(83907341), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Indicates entity or entities that own this object.</summary>
  [DispId(83907342)]
  SketchEntitiesEnumerator OwnedBy { [DispId(83907342), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether this entity is visible only when editing the sketch.</summary>
  [DispId(83907343)]
  bool SketchOnly { [DispId(83907343), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83907343), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the sketch block that contains this object. This is the same SketchBlock returned as the last item in the SketchBlockPath property. This property returns Nothing if this object does not belong to a sketch block and lives directly under a sketch.</summary>
  [DispId(83907344)]
  SketchBlock ContainingSketchBlock { [DispId(83907344), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the path of sketch blocks at the leaf of which this sketch object is found. The enumerator returns a count of 0 if the object lives directly under a sketch.</summary>
  [DispId(83907345)]
  SketchBlocksEnumerator SketchBlockPath { [DispId(83907345), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Specifies whether curvature information is displayed for the spline.</summary>
  [DispId(84018945)]
  bool CurvatureDisplay { [DispId(84018945), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84018945), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the sketch point that defines the position of the end of the spline.</summary>
  [DispId(84018946)]
  SketchPoint EndSketchPoint { [DispId(84018946), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that retruns a BSplineCurve2d geometry object.&amp;nbsp;The object returned represents a 'snapshot' view of the current state of the spline.</summary>
  [DispId(84018947)]
  BSplineCurve2d Geometry { [DispId(84018947), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns b-spline geometry that represents this spline in model space.</summary>
  [DispId(84018948)]
  BSplineCurve Geometry3d { [DispId(84018948), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns information regarding the custom line type in use. The method returns a failure if the return value of the LineType property is not kCustomLineType.</summary>
  /// <param name="LineTypeName">
  ///     <summary>Output string that returns the name of the line type.</summary>
  /// </param>
  /// <param name="LineTypeDescription">
  ///     <summary>Output string that returns the description of the line type.</summary>
  /// </param>
  /// <returns />
  [DispId(84018949)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCustomLineType([MarshalAs(UnmanagedType.BStr)] out string LineTypeName, [MarshalAs(UnmanagedType.BStr)] out string LineTypeDescription);

  /// <summary>Method that returns all of the information that defines the equation for this curve.&amp;nbsp;To edit the equation use the SetEquation method.</summary>
  /// <param name="EquationType">
  ///     <summary>Enum value indicating if the equation is parametric or explicit.</summary>
  /// </param>
  /// <param name="CoordinateSystemType">
  ///     <summary>Enum value indicating if the coordinate system being used is Cartesian or Polar.</summary>
  /// </param>
  /// <param name="XValueOrRadius">
  ///     <summary>Expression that defines the equation for the X value when using a Cartesian coordinate system and the radius when using a Polar coordinate system.</summary>
  /// </param>
  /// <param name="YValueOrTheta">
  ///     <summary>Expression that defines the equation for the Y value when using a Cartesian coordinate system and the theta value (or angle from the X axis) when using a Polar coordinate system.</summary>
  /// </param>
  /// <param name="MinValue">
  ///     <summary>Parameter that defines the minimum value of “t”.  The value can be queried and edited by using the returned Parameter object.</summary>
  /// </param>
  /// <param name="MaxValue">
  ///     <summary>Parameter that defines the maximum value of “t”.  The value can be queried and edited by using the returned Parameter object.</summary>
  /// </param>
  /// <returns />
  [DispId(84018950)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEquation(
    out CurveEquationTypeEnum EquationType,
    out CoordinateSystemTypeEnum CoordinateSystemType,
    [MarshalAs(UnmanagedType.BStr)] out string XValueOrRadius,
    [MarshalAs(UnmanagedType.BStr)] out string YValueOrTheta,
    [MarshalAs(UnmanagedType.Interface)] out Parameter MinValue,
    [MarshalAs(UnmanagedType.Interface)] out Parameter MaxValue);

  /// <summary>Gets the length of the entity in centimeters.</summary>
  [DispId(84018951)]
  double Length { [DispId(84018951), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the LineDefinitionSpace applied to this sketch spline.</summary>
  [DispId(84018952)]
  LineDefinitionSpaceEnum LineDefinitionSpace { [DispId(84018952), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84018952), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the LineScale applied to this sketch spline.</summary>
  [DispId(84018953)]
  double LineScale { [DispId(84018953), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84018953), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the LineType applied to this sketch spline.</summary>
  [DispId(84018954)]
  LineTypeEnum LineType { [DispId(84018954), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84018954), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the LineWeight applied to this sketch spline.</summary>
  [DispId(84018955)]
  double LineWeight { [DispId(84018955), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84018955), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the color applied to this sketch spline.</summary>
  [DispId(84018956)]
  Color OverrideColor { [DispId(84018956), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84018956), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that sets a custom line type to the curve from the specified .lin file. The method automatically changes the value of LineType property to kCustomLineType.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the full file name of the *.lin file containing the custom line types.</summary>
  /// </param>
  /// <param name="LineTypeName">
  ///     <summary>OInput string that specifies the name of the line type.</summary>
  /// </param>
  /// <param name="ReplaceExisting">
  ///     <summary>Input Boolean that specifies whether to replace the existing line type if a line type of the same name exists.  If set to False, and a line type of the same name exists, this method returns an error.</summary>
  /// </param>
  /// <returns />
  [DispId(84018957)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCustomLineType([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.BStr), In] string LineTypeName, [In] bool ReplaceExisting);

  /// <summary>Method that returns edits the information of the curve.&amp;nbsp;You can use the GetEquation method to get the current equation values.</summary>
  /// <param name="EquationType">
  ///     <summary>Enum value indicating if the equation is parametric or explicit.</summary>
  /// </param>
  /// <param name="CoordinateSystemType">
  ///     <summary>Enum value indicating if the coordinate system being used is Cartesian or Polar.</summary>
  /// </param>
  /// <param name="XValueOrRadius">
  ///     <summary>Expression that defines the equation for the X value when using a Cartesian coordinate system and the radius when using a Polar coordinate system.</summary>
  /// </param>
  /// <param name="YValueOrTheta">
  ///     <summary>Expression that defines the equation for the Y value when using a Cartesian coordinate system and the theta value (or angle from the X axis) when using a Polar coordinate system.</summary>
  /// </param>
  /// <param name="MinValue">
  ///     <summary>Input Variant that defines the the minimum value of “t”. This can be either a numeric value or a string and is assigned to the associated parameter. If a string is input, the resulting equation must be unitless.</summary>
  /// </param>
  /// <param name="MaxValue">
  ///     <summary>Input Variant that defines the the maximum value of “t”. This can be either a numeric value or a string and is assigned to the associated parameter. If a string is input, the resulting equation must be unitless.</summary>
  /// </param>
  /// <returns />
  [DispId(84018958)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEquation(
    [In] CurveEquationTypeEnum EquationType,
    [In] CoordinateSystemTypeEnum CoordinateSystemType,
    [MarshalAs(UnmanagedType.BStr), In] string XValueOrRadius,
    [MarshalAs(UnmanagedType.BStr), In] string YValueOrTheta,
    [MarshalAs(UnmanagedType.Struct), In] object MinValue,
    [MarshalAs(UnmanagedType.Struct), In] object MaxValue);

  /// <summary>Gets the sketch point that defines the position of the start of the elliptical arc.</summary>
  [DispId(84018960)]
  SketchPoint StartSketchPoint { [DispId(84018960), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  SketchEquationCurve NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
