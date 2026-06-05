// Decompiled with JetBrains decompiler
// Type: Inventor.LinePlaneAndAngleWorkPlaneDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that allows you to get and set the information that specifies a work plane that passes through a line and is a specified angle to a plane.</summary>
[Guid("46785C45-7F4A-11D4-8DDB-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface LinePlaneAndAngleWorkPlaneDef
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property returning the parent WorkPlane object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  WorkPlane Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that gets all of the data defining a work planed defined by a line, plane and an angle. The work plane passes through the line and is a specified angle to the plane.</summary>
  /// <param name="Line">
  ///     <summary>Output object that represents a line. This object can be a linear Edge, WorkAxis, or SketchLine object. The work plane passes through this line.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Output object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object. The angle of the work plane is measured with respect to this plane.</summary>
  /// </param>
  /// <param name="Angle">
  ///     <summary>Output Parameter that defines the angle of the work plane to the plane. The positive angle direction is computed by crossing the axis vector with the plane normal vector.</summary>
  /// </param>
  /// <returns />
  [DispId(83889153 /*0x05000C01*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.IDispatch)] out object Line, [MarshalAs(UnmanagedType.IDispatch)] out object Plane, [MarshalAs(UnmanagedType.Interface)] out Parameter Angle);

  /// <summary>Property that returns the line of a line, plane and angle defined work plane. This object can be a linear Edge, WorkAxis, or SketchLine object. The work plane passes through the line.</summary>
  [DispId(83889155 /*0x05000C03*/)]
  object Line { [DispId(83889155 /*0x05000C03*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that indicates the plane of a line, plane and angle defined work plane. This object can be a planar Face, WorkPlane, or Sketch object. The angle of the plane is measured with respect to this plane.</summary>
  [DispId(83889156 /*0x05000C04*/)]
  object Plane { [DispId(83889156 /*0x05000C04*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parameter controlling the angle of a line, plane and angle defined work plane. The angle of the plane can be read and modified by accessing the returned Parameter object. The positive angle direction is computed by crossing the axis vector with the plane normal vector. Changes made will not be visible until the model is recomputed.</summary>
  [DispId(83889157 /*0x05000C05*/)]
  Parameter Angle { [DispId(83889157 /*0x05000C05*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
