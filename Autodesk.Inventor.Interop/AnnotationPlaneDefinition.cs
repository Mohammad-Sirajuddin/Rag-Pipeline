// Decompiled with JetBrains decompiler
// Type: Inventor.AnnotationPlaneDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The AnnotationPlaneDefinition object represents the information used to define an annotation plane.  It’s not the actual annotation plane, but only the definition of a plane.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("740E1B50-7EC5-4C4E-B94B-CCEB4FB5C489")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface AnnotationPlaneDefinition
{
  [DispId(84029708)]
  Inventor.Application _Application { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84029708), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns the parent annotation plane this definition is associated with.&amp;nbsp;This property can be Nothing in the case the definition was created using either the CreateAnnotationPlaneDefinitionUsingIntents or CreateAnnotationPlaneDefinitionUsingPlane methods of the ModelAnnotations object.</summary>
  [DispId(84029700)]
  AnnotationPlane Parent { [DispId(84029700), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property returning kAnnotationPlaneDefinitionObject indicating this object’s type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns origin of the annotation plane in model space.</summary>
  [DispId(84029699)]
  Point Origin { [DispId(84029699), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the orientation of the x axis of the annotation plane in model space.</summary>
  [DispId(84029705)]
  Line XAxis { [DispId(84029705), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that sets and gets the entity that defines the x axis of the annotation plane.</summary>
  [DispId(84029704)]
  object XAxisEntity { [DispId(84029704), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(84029704), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Read-write property that gets and sets the rotation of the x-axis in radians against the XAxisEntity. Valid value is in (-Pi, Pi].</summary>
  [DispId(84029707)]
  double XAxisRotation { [DispId(84029707), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84029707), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the plane geometry indicating the position and orientation of the annotation plane in model space.</summary>
  [DispId(84029702)]
  Plane Plane { [DispId(84029702), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the planar entity the annotation plane is associated with.&amp;nbsp;This property can return Nothing in the case it’s not associated with a planar entity.</summary>
  [DispId(84029701)]
  object PlanarEntity { [DispId(84029701), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-only property that returns a matrix indicating the position and orientation of the annotation plane in model space.</summary>
  [DispId(84029703)]
  Matrix Transformation { [DispId(84029703), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that takes a 2d coordinate in annotation plane space, and returns a Point3d containing the coordinates of the point in model space.</summary>
  /// <param name="AnnotationPlaneCoordinate">
  ///     <summary>Input Point2d object defining the 2d coordinate in annotation plane space.</summary>
  /// </param>
  /// <returns />
  [DispId(84029697)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point AnnotationPlaneToModel([MarshalAs(UnmanagedType.Interface), In] Point2d AnnotationPlaneCoordinate);

  /// <summary>Method that takes a 3d coordinate in model space, projects it onto the annotation plane along the normal of the plane and returns a Point2d object containing the resulting coordinate point in annotation plane space.</summary>
  /// <param name="ModelCoordinate">
  ///     <summary>Input Point object defining the 3d coordinate in model space.</summary>
  /// </param>
  /// <returns />
  [DispId(84029698)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point2d ModelToAnnotationPlane([MarshalAs(UnmanagedType.Interface), In] Point ModelCoordinate);

  /// <summary>Method that creates a copy of this AnnotationPlaneDefinition object. The new AnnotationPlaneDefinition object is independent any annotation plane. It can edited and used as input to edit an existing annotation plane or to create a new annotation plane.</summary>
  /// <returns />
  [DispId(84029706)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AnnotationPlaneDefinition Copy();
}
