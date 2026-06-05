// Decompiled with JetBrains decompiler
// Type: Inventor.MapPointCurve
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The MapPointCurve object is used to define a set of mapping points between sections in a loft feature.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("52909F65-AE2E-4997-B3F5-527FE09BF5BE")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface MapPointCurve
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that specifies the number of MapPoints in the set.</summary>
  [DispId(83945985)]
  int PointCount { [DispId(83945985), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that sets the position of the map point. The entity implicitly defines which section the point is for. The position of the map points is defined using a 3D coordinate point. If a map point already exists for the section the input entity is a member of, the current map point will be replaced.</summary>
  /// <param name="Entity">
  ///     <summary>Input entity that is a component of a section. Valid input is a SketchEntity, SketchEntity3D, Edge, WorkPoint or Vertex.</summary>
  /// </param>
  /// <param name="Value">
  ///     <summary>Input Double that defines the position of the map point along the input entity as a percentage of the length of the entity. The input value should be between 0 and 1.</summary>
  /// </param>
  /// <returns />
  [DispId(83945986)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPosition([MarshalAs(UnmanagedType.IDispatch), In] object Entity, [In] double Value);

  /// <summary>Method that sets the position of the map point using a 3D coordinate. The index corresponds with the section of the same index. If a map point already exists for the section the input entity is a member of, the current map point will be replaced.</summary>
  /// <param name="SectionIndex">
  ///     <summary>Input Long that identifies which section the map point is being defined for. The index corresponds with the section of the same index.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input that defines the coordinate position of the map point. The input point will be projected to the nearest point along the specified section.</summary>
  /// </param>
  /// <returns />
  [DispId(83945987)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPositionUsingPoint([In] int SectionIndex, [MarshalAs(UnmanagedType.Interface), In] Point Position);

  /// <summary>Method that gets the position of the specified map point along the input entity.</summary>
  /// <param name="Index">
  ///     <summary>Input Long that defines which map point to get the position for. The first map point has an index of 1.</summary>
  /// </param>
  /// <param name="Entity">
  ///     <summary>Output entity that is the component of the section that was used to define the position of the map point. This argument can be a SketchEntity, SketchEntity3D, Edge, WorkPoint or Vertex.</summary>
  /// </param>
  /// <param name="Result">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83945988)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetPosition([In] int Index, [MarshalAs(UnmanagedType.IDispatch)] out object Entity, out double Result);

  /// <summary>Method that returns the position of the specified map point in 3D space.</summary>
  /// <param name="Index">
  ///     <summary>Input Long that defines which map point to get the position for. The first map point has an index of 1 and corresponds with the section of the same index.</summary>
  /// </param>
  /// <returns />
  [DispId(83945989)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Point GetPositionPoint([In] int Index);

  /// <summary>Method that deletes this set of mapping points for a loft.</summary>
  /// <returns />
  [DispId(83945990)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();
}
