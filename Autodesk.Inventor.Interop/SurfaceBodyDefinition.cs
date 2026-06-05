// Decompiled with JetBrains decompiler
// Type: Inventor.SurfaceBodyDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The SurfaceBodyDefinition represents a transient definition of a B-Rep object.</summary>
[Guid("4D662CE2-D29B-42E0-BA74-715C311E5630")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SurfaceBodyDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that creates a transient SurfaceBody object based on the B-Rep defined within this SurfaceBodyDefinition object.</summary>
  /// <param name="Errors">
  ///     <summary>Output NameValueMap that contains a list of any errors that occurred during the creation of the surface body. This list will be empty if no errors occurred.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>List of options to control certain behaviors during the creation of the surface body. The various options are listed below. * DoStitch ' Boolean value that specifies if the faces should be stitched together to create a connected set of faces or a solid if they result in a completely closed volume. If this value is True or is not specified stitching will be attempted. A value of False indicates that no stitching is attempted and the defined topology is used. * MergeFaces ' Boolean value that specifies if the analytic faces should be merged where possible. If this value is False or is not specified then no merging is done. A value of True indicates that faces should be merged.</summary>
  /// </param>
  /// <returns />
  [DispId(50435073)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SurfaceBody CreateTransientSurfaceBody([MarshalAs(UnmanagedType.Interface)] out NameValueMap Errors, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);

  /// <summary>Property that returns the collection of EdgeDefinition objects associated with this SurfaceBodyDefinition object.</summary>
  [DispId(50435074)]
  EdgeDefinitions EdgeDefinitions { [DispId(50435074), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of LumpDefinition objects associated with this SurfaceBodyDefinition object. The primary use of the LumpDefinitions collection is to create new LumpDefinition objects.</summary>
  [DispId(50435075)]
  LumpDefinitions LumpDefinitions { [DispId(50435075), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of VertexlDefinition objects associated with this SurfaceBodyDefinition object. The primary use of the VertexDefinitions collection is to create new VertexDefinition objects.</summary>
  [DispId(50435076)]
  VertexDefinitions VertexDefinitions { [DispId(50435076), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
