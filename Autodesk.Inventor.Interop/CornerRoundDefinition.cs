// Decompiled with JetBrains decompiler
// Type: Inventor.CornerRoundDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The CornerRoundDefinition object is a utility object used for creating, querying, and editing sheet metal corner round features.</summary>
[Guid("21BBAED3-F2FD-4A60-9AE4-7A10A8E2BC2D")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface CornerRoundDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of edge sets defined within this CornerRoundDefinition object.</summary>
  [DispId(151011073)]
  int EdgeSetCount { [DispId(151011073), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(151011074)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CornerRoundEdgeSet get_EdgeSetItem([In] int Index);

  /// <summary>Property that returns the parent CornerRoundFeature of this CornerRoundDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  CornerRoundFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new edge set within the corner round definition.</summary>
  /// <param name="CornerEdges">
  ///     <summary>Input EdgesCollection object that contains all of the corners to apply a corner round on. Any non-corner edges will be ignored.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Variant that defines the corner radius. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151011075)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CornerRoundEdgeSet AddEdgeSet([MarshalAs(UnmanagedType.Interface), In] EdgeCollection CornerEdges, [MarshalAs(UnmanagedType.Struct), In] object Radius);

  /// <summary>Method that removes the specified CornerRoundEdgeSet object from this CornerRoundDefinition object. This results in all the corner round being removed from the edges in this edge set.</summary>
  /// <param name="Index">
  ///     <summary>Input Long value that specifies the index of the CornerRoundEdgeSet to return. If an out of range index is provided, an error occurs.</summary>
  /// </param>
  /// <returns />
  [DispId(151011076)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveEdgeSet([In] int Index);

  /// <summary>Function that creates a copy of this CornerRoundDefinition object. The copy is independent of any other object and can be edited without affecting anything else. It can then be used as input to either modify an existing corner round or create a new corner round feature.</summary>
  /// <returns />
  [DispId(151011077)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CornerRoundDefinition Copy();
}
