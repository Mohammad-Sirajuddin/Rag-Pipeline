// Decompiled with JetBrains decompiler
// Type: Inventor.PointCloudPlaneProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PointCloudPlaneProxy Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("E65DEA7B-63C6-4F6E-9FCE-8177FEE904F9")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface PointCloudPlaneProxy
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  PointCloud Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns a Plane object which provides the location and orientation of the inferred plane.</summary>
  [DispId(84032001)]
  Plane Geometry { [DispId(84032001), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the full definition of a bounded rectangular plane.</summary>
  /// <param name="Plane">
  ///     <summary>Output Plane object that defines the position and orientation of the plane.  The Plane object is boundless.  The origin point of this plane is at the center of the bounded plane.</summary>
  /// </param>
  /// <param name="LengthDirection">
  ///     <summary>Output UnitVector object that specifies the direction that the length of the plane goes in.  This vector will also be perpendicular to the plane normal vector.</summary>
  /// </param>
  /// <param name="Length">
  ///     <summary>The length of the plane in centimeters.  This is the entire length of the bounded plane.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>The height of the plane in centimeters.  This is the entire height of the bounded plane.</summary>
  /// </param>
  /// <returns />
  [DispId(84032002)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPlaneRectangle(
    [MarshalAs(UnmanagedType.Interface)] out Plane Plane,
    [MarshalAs(UnmanagedType.Interface)] out UnitVector LengthDirection,
    out double Length,
    out double Height);

  /// <summary>Get the source object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  PointCloudPlane NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Get the component occurrence context through which the native object is being seen through.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
