// Decompiled with JetBrains decompiler
// Type: Inventor.PlaneAndPointWorkPlaneDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that allows you to get and set the information that specifies a work plane that is parallel to an existing plane and passes through an existing point.</summary>
[Guid("46785C4B-7F4A-11D4-8DDB-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface PlaneAndPointWorkPlaneDef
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

  /// <summary>Method that gets all of the data defining a work planed defined by a plane and a point. The work plane is parallel to the plane and passes through the point.</summary>
  /// <param name="Plane">
  ///     <summary>Output object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>Output object that represents a Point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <returns />
  [DispId(83888897 /*0x05000B01*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.IDispatch)] out object Plane, [MarshalAs(UnmanagedType.IDispatch)] out object Point);

  /// <summary>Property that returns the plane of a plane and point defined work plane. This object can be a planar Face, WorkPlane, or Sketch object. The work plane is parallel to the plane.</summary>
  [DispId(83888899 /*0x05000B03*/)]
  object Plane { [DispId(83888899 /*0x05000B03*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the point of a plane and point defined work plane. The point can be a WorkPoint, Vertex, or SketchPoint object. The work plane passes through the point.</summary>
  [DispId(83888900 /*0x05000B04*/)]
  object Point { [DispId(83888900 /*0x05000B04*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
}
