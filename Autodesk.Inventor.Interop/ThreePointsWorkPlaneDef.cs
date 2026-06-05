// Decompiled with JetBrains decompiler
// Type: Inventor.ThreePointsWorkPlaneDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that allows you to get and set the information that specifies a work plane defined by three points.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("46785C3F-7F4A-11D4-8DDB-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ThreePointsWorkPlaneDef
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

  /// <summary>Method that gets all of the data defining a work planed defined by three points. Point1 to Point2 defines the positive X axis and Point3 defines the positive Y direction.</summary>
  /// <param name="Point1">
  ///     <summary>Output object that represents a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <param name="Point2">
  ///     <summary>Output object that represents a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <param name="Point3">
  ///     <summary>Output object that represents a point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  /// </param>
  /// <returns />
  [DispId(83888129 /*0x05000801*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.IDispatch)] out object Point1, [MarshalAs(UnmanagedType.IDispatch)] out object Point2, [MarshalAs(UnmanagedType.IDispatch)] out object Point3);

  /// <summary>Property that returns the first point of a three point defined work plane. The first point defines the origin of the work plane. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  [DispId(83888131 /*0x05000803*/)]
  object Point1 { [DispId(83888131 /*0x05000803*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the second point of a three point defined work plane. The second point defines the X-axis in relation to the first point. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  [DispId(83888132 /*0x05000804*/)]
  object Point2 { [DispId(83888132 /*0x05000804*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the third point of a three point defined work plane. The third point defines the positive y-axis direction of the work plane. This object can be a WorkPoint, Vertex, or SketchPoint object.</summary>
  [DispId(83888133 /*0x05000805*/)]
  object Point3 { [DispId(83888133 /*0x05000805*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
}
