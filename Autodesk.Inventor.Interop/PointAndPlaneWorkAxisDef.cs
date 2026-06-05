// Decompiled with JetBrains decompiler
// Type: Inventor.PointAndPlaneWorkAxisDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that allows you to get and set the information that specifies a work axis that is normal to a plane and passes through a point.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[Guid("28DD48C1-8D70-11D4-8DDE-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface PointAndPlaneWorkAxisDef
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property returning the parent WorkAxis object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  WorkAxis Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that gets all of the data defining a work axis that is normal to a plane and passes through a point.</summary>
  /// <param name="Point">
  ///     <summary>Output object that represents a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Output object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <returns />
  [DispId(83892481)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.IDispatch)] out object Point, [MarshalAs(UnmanagedType.IDispatch)] out object Plane);

  /// <summary>Property that returns the point of a work axis that is normal to a plane and passes through a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  [DispId(83892483)]
  object Point { [DispId(83892483), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the plane of a work axis that is normal to a plane and passes through a point. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  [DispId(83892484)]
  object Plane { [DispId(83892484), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
}
