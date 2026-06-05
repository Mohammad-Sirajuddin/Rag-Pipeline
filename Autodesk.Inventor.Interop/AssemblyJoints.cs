// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyJoints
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

/// <summary>The AssemblyJoints object is a collection that provides access to all of the existing assembly joints in the document and provided access to the functions to create new joints.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("EF706A55-28C3-41A6-8D99-EE900BDBCD9D")]
[ComImport]
public interface AssemblyJoints : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  AssemblyJoint this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new AssemblyJoint. The new created AssemblyJoint is returned.</summary>
  /// <param name="AssemblyJointDef">
  ///     <summary>Input AssemblyJointDefinition object that defines the assembly joint you want to create.</summary>
  /// </param>
  /// <returns />
  [DispId(100706049)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AssemblyJoint Add([MarshalAs(UnmanagedType.Interface), In] AssemblyJointDefinition AssemblyJointDef);

  /// <summary>Method that creates a new AssemblyJointDefinition object.</summary>
  /// <param name="JointType">
  ///     <summary>Input AssemblyJointTypeEnum value that specifies the type of AssemblyJoint.</summary>
  /// </param>
  /// <param name="OriginOne">
  ///                 <summary>Input GeometryIntent object that defines the first origin and origin direction of the connection on an occurrence that being connected with others. Valid geometries for defining the first origin and origin direction are:
  /// Linear edge or sketch line on which the start/mid/end point can be specified as origin. The direction of the linear object defines the origin direction.
  /// Circular/elliptical edge or sketch entity which the center will be used as origin. The normal of the object defines the origin direction.
  /// Cylindrical/conical/elliptical-cylindrical face which the start/mid/end point on the axis of the face can be specified as origin. The axis of the face defines the origin direction.
  /// Toroidal/spherical face which the center will be used as origin. The axis of the toroidal face defines the origin direction.
  /// Planar face that has linear/circular/elliptical edges which the start/mid/end point of linear edge or center of circular/elliptical edge can be specified as origin. The normal of the planar face defines the origin direction. </summary>
  ///             </param>
  /// <param name="OriginTwo">
  ///                 <summary>Input GeometryIntent object that defines the second origin and origin direction of the connection on an occurrence that the first occurrence will be connected to.
  /// Refer to OriginOne for the valid geometries for defining the second origin and origin direction.</summary>
  ///             </param>
  /// <returns />
  [DispId(100706050)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AssemblyJointDefinition CreateAssemblyJointDefinition(
    [In] AssemblyJointTypeEnum JointType,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent OriginOne,
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent OriginTwo);
}
