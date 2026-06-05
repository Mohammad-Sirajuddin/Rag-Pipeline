// Decompiled with JetBrains decompiler
// Type: Inventor.LineAndPlaneWorkAxisDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that allows you to get and set the information that specifies a work axis that is along a line defined by projecting a line onto a plane along the plane normal.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("28DD48C3-8D70-11D4-8DDE-0010B541CAA8")]
[ComImport]
public interface LineAndPlaneWorkAxisDef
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

  /// <summary>Method that gets all of the data defining a work axis that is along a line defined by projecting a line onto a plane along the plane normal.</summary>
  /// <param name="Line">
  ///     <summary>Output object that represents a line. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  /// </param>
  /// <param name="Plane">
  ///     <summary>Output object that represents a plane. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  /// </param>
  /// <returns />
  [DispId(83892737)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.IDispatch)] out object Line, [MarshalAs(UnmanagedType.IDispatch)] out object Plane);

  /// <summary>Property that returns the point of a work axis that is along a line defined by projecting a line onto a plane along the plane normal. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  [DispId(83892739)]
  object Line { [DispId(83892739), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that indicates the plane of a work axis that is along a line defined by projecting a line onto a plane along the plane normal. This object can be a planar Face, WorkPlane, or Sketch object.</summary>
  [DispId(83892740)]
  object Plane { [DispId(83892740), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
}
