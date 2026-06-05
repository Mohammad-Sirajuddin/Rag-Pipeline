// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyJointDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The AssemblyJointDefinition is not an assembly joint but is an object that contains all of the information that defines an assembly joint. It is used to create new joints and to edit existing joints.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("AB9D8E26-4BEC-4E22-84B0-B1ECDED332D8")]
[ComImport]
public interface AssemblyJointDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-write property that gets and sets the type of AssemblyJoint.</summary>
  [DispId(100706305)]
  AssemblyJointTypeEnum JointType { [DispId(100706305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100706305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the first origin associated with the assembly joint object.</summary>
  [DispId(100706306)]
  GeometryIntent OriginOne { [DispId(100706306), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100706306), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the second origin associated with the assembly joint object.</summary>
  [DispId(100706307)]
  GeometryIntent OriginTwo { [DispId(100706307), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100706307), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets whether flip the origin direction defined by OriginOne.</summary>
  [DispId(100706308)]
  bool FlipOriginDirection { [DispId(100706308), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100706308), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether flip the alignment direction defined by AlignmentOne.</summary>
  [DispId(100706309)]
  bool FlipAlignmentDirection { [DispId(100706309), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100706309), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the translation between the first and second origins along the Z-axis.</summary>
  [DispId(100706310)]
  object Gap { [DispId(100706310), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100706310), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-only property that returns the parent AssemblyJoint object. This returns Nothing when the AssemblyJointDefinition is not associated with an AssemblyJoint object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  AssemblyJoint Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the linear position of the first occurrence relative to the second occurrence that the assembly joint object.</summary>
  [DispId(100706311)]
  object LinearPosition { [DispId(100706311), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100706311), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that indicates if the assembly joint has linear position end limit that the linear position value should not exceed to be valid.</summary>
  [DispId(100706312)]
  bool HasLinearPositionEndLimit { [DispId(100706312), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100706312), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that indicates if the assembly joint has linear position start limit that the linear position value should not be less than it to be valid.</summary>
  [DispId(100706313)]
  bool HasLinearPositionStartLimit { [DispId(100706313), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100706313), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the linear position end limit for the assembly joint object.</summary>
  [DispId(100706314)]
  object LinearPositionEndLimit { [DispId(100706314), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100706314), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the linear position start limit for the assembly joint object.</summary>
  [DispId(100706315)]
  object LinearPositionStartLimit { [DispId(100706315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100706315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the angular position around the origin direction of the first occurrence the assembly joint object is between with.</summary>
  [DispId(100706316)]
  object AngularPosition { [DispId(100706316), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100706316), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that indicates if the assembly joint has angular position start and end limits that the angular position value should not exceed to be valid.</summary>
  [DispId(100706317)]
  bool HasAngularPositionLimits { [DispId(100706317), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100706317), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the angular position end limit for the assembly joint object.</summary>
  [DispId(100706318)]
  object AngularPositionEndLimit { [DispId(100706318), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100706318), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the angular position start limit for the assembly joint object.</summary>
  [DispId(100706319)]
  object AngularPositionStartLimit { [DispId(100706319), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100706319), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the geometry object that defines the first alignment for the assembly joint.</summary>
  [DispId(100706320)]
  object AlignmentOne { [DispId(100706320), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(100706320), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Read-write property that gets and sets the geometry object that defines the alignment for the second component.</summary>
  [DispId(100706321)]
  object AlignmentTwo { [DispId(100706321), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(100706321), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Method that creates a copy of this AssemblyJointDefinition object. The new AssemblyJointDefinition is independent of any assembly joint. It can be edited and used as input to edit an existing joint or to create a new assembly joint.</summary>
  /// <returns />
  [DispId(100706322)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AssemblyJointDefinition Copy();

  /// <summary>Read-only property that returns the definition type of the first joint origin.</summary>
  [DispId(100706323)]
  AssemblyJointOriginDefinitionTypeEnum OriginOneDefinitionType { [DispId(100706323), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the offset of the OriginOne along origin X-axis direction. This returns Empty if the OriginOneDefinitonType is not equal to kOffsetOriginDefinitionType.</summary>
  [DispId(100706324)]
  object OriginOneXOffset { [DispId(100706324), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; }

  /// <summary>Read-only property that returns the referenced geometry that used to define the offset of the OriginOne along X-axis direction. This returns Nothing if the offset is not referencing any geometry.</summary>
  [DispId(100706325)]
  object OriginOneXOffsetReferencedGeometry { [DispId(100706325), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; }

  /// <summary>Read-only property that returns the offset of the OriginOne along origin Y-axis direction. This returns Empty if the OriginOneDefinitonType is not equal to kOffsetOriginDefinitionType.</summary>
  [DispId(100706326)]
  object OriginOneYOffset { [DispId(100706326), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; }

  /// <summary>Read-only property that returns the referenced geometry that used to define the offset of the OriginOne along Y-axis direction. This returns Nothing if the offset is not referencing any geometry.</summary>
  [DispId(100706327)]
  object OriginOneYOffsetReferencedGeometry { [DispId(100706327), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; }

  /// <summary>Read-only property that returns the two referenced planar faces to define the projecting plane for OriginOne. This returns Nothing if the OriginOneDefinitonType is not equal to kBetweenTwoFacesOriginDefinitionType.</summary>
  [DispId(100706328)]
  FaceCollection OriginOneReferencedFaces { [DispId(100706328), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that sets assembly joint origin as infer origin for OriginOne.</summary>
  /// <returns />
  [DispId(100706329)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOriginOneAsInfer();

  /// <summary>Method that sets assembly joint origin as offset origin for OriginOne.</summary>
  /// <param name="XOffset">
  ///     <summary>Input Variant object to specify the offset value along the X-axis. A numeric or string value can be supplied for this argument and a parameter will be automatically created after the joint is created. If a numeric value is supplied, the value is in centimeters, and the parameter is set to the value specified. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document length unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a length “d1+3 in”. If a geometry is provided, the offset value will be calculated with the OriginOne and the geometry. Valid geometries are Edge, Face, WorkPlane, WorkAxis and their proxies.</summary>
  /// </param>
  /// <param name="YOffset">
  ///     <summary>Input Variant object to specify the offset value along the Y-axis. A numeric or string value can be supplied for this argument and a parameter will be automatically created after the joint is created. If a numeric value is supplied, the value is in centimeters, and the parameter is set to the value specified. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document length unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a length “d1+3 in”. If a geometry is provided, the offset value will be calculated with the OriginOne and the geometry. Valid geometries are Edge, Face, WorkPlane, WorkAxis and their proxies.</summary>
  /// </param>
  /// <returns />
  [DispId(100706330)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOriginOneAsOffset([MarshalAs(UnmanagedType.Struct), In] object XOffset, [MarshalAs(UnmanagedType.Struct), In] object YOffset);

  /// <summary>Method that sets assembly joint origin as between two faces origin for OriginOne.</summary>
  /// <param name="ReferencedFaces">
  ///     <summary>Input FaceCollection object with two planar faces to define the projecting plane for the assembly joint origin.</summary>
  /// </param>
  /// <returns />
  [DispId(100706331)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOriginOneAsBetweenTwoFaces([MarshalAs(UnmanagedType.Interface), In] FaceCollection ReferencedFaces);

  /// <summary>Read-only property that returns the definition type of the second joint origin.</summary>
  [DispId(100706332)]
  AssemblyJointOriginDefinitionTypeEnum OriginTwoDefinitionType { [DispId(100706332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the offset of the OriginTwo along origin X-axis direction. This returns Empty if the OriginTwoDefinitonType is not equal to kOffsetOriginDefinitionType.</summary>
  [DispId(100706333)]
  object OriginTwoXOffset { [DispId(100706333), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; }

  /// <summary>Read-only property that returns the referenced geometry that used to define the offset of the OriginTwo along X-axis direction. This returns Nothing if the offset is not referencing any geometry.</summary>
  [DispId(100706334)]
  object OriginTwoXOffsetReferencedGeometry { [DispId(100706334), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; }

  /// <summary>Read-only property that returns the offset of the OriginTwo along origin Y-axis direction. This returns Empty if the OriginTwoDefinitonType is not equal to kOffsetOriginDefinitionType.</summary>
  [DispId(100706335)]
  object OriginTwoYOffset { [DispId(100706335), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; }

  /// <summary>Read-only property that returns the referenced geometry that used to define the offset of the OriginTwo along Y-axis direction. This returns Nothing if the offset is not referencing any geometry.</summary>
  [DispId(100706336)]
  object OriginTwoYOffsetReferencedGeometry { [DispId(100706336), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; }

  /// <summary>Read-only property that returns the two referenced planar faces to define the projecting plane for OriginTwo. This returns Nothing if the OriginTwoDefinitonType is not equal to kBetweenTwoFacesOriginDefinitionType.</summary>
  [DispId(100706337)]
  FaceCollection OriginTwoReferencedFaces { [DispId(100706337), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that sets assembly joint origin as infer origin for OriginTwo.</summary>
  /// <returns />
  [DispId(100706338)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOriginTwoAsInfer();

  /// <summary>Method that sets assembly joint origin as offset origin for OriginTwo.</summary>
  /// <param name="XOffset">
  ///     <summary>Input Variant object to specify the offset value along the X-axis. A numeric or string value can be supplied for this argument and a parameter will be automatically created after the joint is created. If a numeric value is supplied, the value is in centimeters, and the parameter is set to the value specified. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document length unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a length “d1+3 in”. If a geometry is provided, the offset value will be calculated with the OriginTwo and the geometry. Valid geometries are Edge, Face, WorkPlane, WorkAxis and their proxies.</summary>
  /// </param>
  /// <param name="YOffset">
  ///     <summary>Input Variant object to specify the offset value along the Y-axis. A numeric or string value can be supplied for this argument and a parameter will be automatically created after the joint is created. If a numeric value is supplied, the value is in centimeters, and the parameter is set to the value specified. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document length unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a length “d1+3 in”. If a geometry is provided, the offset value will be calculated with the OriginTwo and the geometry. Valid geometries are Edge, Face, WorkPlane, WorkAxis and their proxies.</summary>
  /// </param>
  /// <returns />
  [DispId(100706339)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOriginTwoAsOffset([MarshalAs(UnmanagedType.Struct), In] object XOffset, [MarshalAs(UnmanagedType.Struct), In] object YOffset);

  /// <summary>Method that sets assembly joint origin as between two faces origin for OriginTwo.</summary>
  /// <param name="ReferencedFaces">
  ///     <summary>Input FaceCollection object with two planar faces to define the projecting plane for the assembly joint origin.</summary>
  /// </param>
  /// <returns />
  [DispId(100706340)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOriginTwoAsBetweenTwoFaces([MarshalAs(UnmanagedType.Interface), In] FaceCollection ReferencedFaces);
}
