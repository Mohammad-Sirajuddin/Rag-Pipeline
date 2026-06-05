// Decompiled with JetBrains decompiler
// Type: Inventor.MeasureTools
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The MeasureTools object provides methods for various measurement related utilities.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("78B3596A-176A-43F5-A65C-4BDFFC042236")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface MeasureTools
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object. It can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServerComponent' when running with the Apprentice Server.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that returns the minimum distance between the two input entities and also returns the closest points associated with both entities (not necessarily on the entity).</summary>
  /// <param name="EntityOne">
  ///     <summary>Object that specifies the first entity.</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Object that specifies the second entity.</summary>
  /// </param>
  /// <param name="EntityOneInferredType">
  ///                 <summary>Optional input InferredTypeEnum that specifies how the geometry of entity one is to be interpreted. Depending on the geometry of the entity one, different options are possible.
  /// If entity one is a cylinder this can be either kNoInference (cylindrical surface) or kInferredLine (axis).
  /// If entity one is a sphere this can be either kNoInference (spherical surface) or kInferredPoint (center).
  /// If entity one is a cone this can be either kNoInference (conical surface) or kInferredLine (axis).
  /// If entity one is a torus this can be either kInferredLine (axis) or kInferredPoint (center).
  /// If entity one is a circular or elliptical curve this can be either kNoInference (the curve) or kInferredPoint (center).
  /// For all other inputs, only kNoInference is valid. </summary>
  ///             </param>
  /// <param name="EntityTwoInferredType">
  ///                 <summary>Optional input InferredTypeEnum that specifies how the geometry of entity two is to be interpreted. Depending on the geometry of the entity two, different options are possible.
  /// If entity two is a cylinder this can be either kNoInference (cylindrical surface) or kInferredLine (axis).
  /// If entity two is a sphere this can be either kNoInference (spherical surface) or kInferredPoint (center).
  /// If entity two is a cone this can be either kNoInference (conical surface) or kInferredLine (axis).
  /// If entity two is a torus this can be either kInferredLine (axis) or kInferredPoint (center).
  /// If entity two is a circular or elliptical curve this can be either kNoInference (the curve) or kInferredPoint (center).
  /// For all other inputs, only kNoInference is valid. </summary>
  ///             </param>
  /// <param name="Context">
  ///                 <summary>Optional output NameValueMap object that returns additional information regarding the measurement. Following are the possible return values (descriptions are below the table): NameValue Type
  /// ClosestPointOnePoint object that returns a transient point closest to entity one in the minimum distance measure. This point may or may not lie on entity one (but will lie on the plane or axis of entity one). If entity one is a position input (Point, Vertex, WorkPoint, etc.), the position of the input entity is returned.
  /// ClosestPointTwoPoint object that returns a transient point closest to entity two in the minimum distance measure. This point may or may not lie on entity two (but will lie on the plane or axis of entity two). If entity two is a position input (Point, Vertex, WorkPoint, etc.), the position of the input entity is returned.
  /// ClosestEntityOneObject type that returns the entity on which the returned ClosestPointOne lies. This is applicable only in the case where the input EntityOne is a ComponentOccurrence (or itG's proxy).
  /// ClosestEntityTwoObject type that returns the entity on which the returned ClosestPointTwo lies. This is applicable only in the case where the input EntityTwo is a ComponentOccurrence (or itG's proxy).
  /// IntersectionFoundBoolean that indicates whether an intersection was found between entities one and two. If True, the method returns a value of 0.</summary>
  ///             </param>
  /// <returns />
  [DispId(50413569)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double GetMinimumDistance(
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo,
    [In] InferredTypeEnum EntityOneInferredType = InferredTypeEnum.kNoInference,
    [In] InferredTypeEnum EntityTwoInferredType = InferredTypeEnum.kNoInference,
    [MarshalAs(UnmanagedType.Struct), In, Out, Optional] ref object Context);

  /// <summary>Method that returns the angle between the input entities. The input entities must all belong to the same document, unless they are transient objects.</summary>
  /// <param name="EntityOne">
  ///     <summary>Object that specifies the first entity. Valid inputs include Face, Edge, Vertex, transient objects (Point, Plane, Cylinder, etc.), work features, 2d and 3d sketch entities, DrawingViewCurve and GeometryIntent objects. Proxy object inputs are supported for assembly documents. For spherical and circular entity inputs, the center is assumed. For cylindrical and conical inputs, the axis is assumed. For toroidal inputs, the axis is assumed, unless the third argument of the method is also supplied in which case the center is assumed. For position inputs (such as Vertex, WorkPoint, Point, etc.) to be valid, all three inputs to the method should be supplied and they must all be position inputs (this implies a 3-point angle measurement).</summary>
  /// </param>
  /// <param name="EntityTwo">
  ///     <summary>Input object that specifies the second entity. Valid inputs include Face, Edge, Vertex, transient objects (Point, Plane, Cylinder, etc.), work features, 2d and 3d sketch entities, DrawingViewCurve and GeometryIntent objects. Proxy object inputs are supported for assembly documents. For spherical and circular entity inputs, the center is assumed. For cylindrical and conical inputs, the axis is assumed. For toroidal inputs, the axis is assumed, unless the third argument of the method is also supplied in which case the center is assumed. For position inputs (such as Vertex, WorkPoint, Point, etc.) to be valid, all three inputs to the method should be supplied and they must all be position inputs (this implies a 3-point angle measurement).</summary>
  /// </param>
  /// <param name="EntityThree">
  ///     <summary>Optional input object that specifies the third entity for a 3-point angle measurement. Valid inputs include spherical &amp; toroidal Face, Vertex, transient objects defining a position (Point, Sphere, etc.), work points, 2d &amp; 3d sketch points, and GeometryIntent objects. Proxy object inputs are supported for assembly documents.</summary>
  /// </param>
  /// <returns />
  [DispId(50413570)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double GetAngle([MarshalAs(UnmanagedType.IDispatch), In] object EntityOne, [MarshalAs(UnmanagedType.IDispatch), In] object EntityTwo, [MarshalAs(UnmanagedType.Struct), In, Optional] object EntityThree);

  /// <summary>Method that returns the total length of a loop.</summary>
  /// <param name="Curves">
  ///                 <summary>Object that specifies the loop. Valid inputs are:
  /// An Edge object
  /// A 2d/3d sketch curve (SketchLine, SketchArc, etc.) (For the above inputs, the method returns the length of the loop that the input entity is a part of (whether open or closed). Based on the input, the method looks for a unique closed loop or a unique open loop (in that order). If one is found, the length is returned else the method returns an error.)
  /// An ObjectCollection containing Edge objects or 2d/3d sketch curve objects. (The collection can contain all the elements of a loop or must contain enough number of elements to uniquely identify a loop. Else the method returns an error. Also, the input curves must be end to end connected and in order.)
  /// An EdgeLoop object
  /// A ProfilePath object
  /// A ProfilePath3D object </summary>
  ///             </param>
  /// <returns />
  [DispId(50413571)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double GetLoopLength([MarshalAs(UnmanagedType.IDispatch), In] object Curves);

  [DispId(50413572)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int GetAnglePrecision([MarshalAs(UnmanagedType.Interface), In] _Document Document);

  [DispId(50413573)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int SetAnglePrecision([MarshalAs(UnmanagedType.Interface), In] _Document Document, [In] int Precision);

  [DispId(50413574)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int GetLengthPrecision([MarshalAs(UnmanagedType.Interface), In] _Document Document);

  [DispId(50413575)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int SetLengthPrecision([MarshalAs(UnmanagedType.Interface), In] _Document Document, [In] int Precision);
}
