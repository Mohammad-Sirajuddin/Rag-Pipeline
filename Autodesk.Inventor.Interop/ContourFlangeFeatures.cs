// Decompiled with JetBrains decompiler
// Type: Inventor.ContourFlangeFeatures
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The ContourFlangeFeatures collection object provides access to the ContourFlangeFeature objects. It"s also through the ContourFlangeFeatures object that you create new ContourFlangeFeature objects.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("A7AF22DD-A689-4BEA-84BF-AEE3496BB26E")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ContourFlangeFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ContourFlangeFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new contour flange feature. The newly created ContourFlangeFeature object is returned.</summary>
  /// <param name="ContourFlangeDefinition">
  ///     <summary>Input ContourFlangeDefinition object that defines the contour flange feature you want to create. A ContourFlangeDefinition object can be created using the ContourFlangeFeatures.CreateContourFlangeDefinition method. It can also be obtained from an existing ContourFlangeFeature object.</summary>
  /// </param>
  /// <returns />
  [DispId(151001601)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ContourFlangeFeature Add([MarshalAs(UnmanagedType.Interface), In] ContourFlangeDefinition ContourFlangeDefinition);

  /// <summary>Method that creates a new ContourFlangeDefinition object.</summary>
  /// <param name="Path">
  ///     <summary>Input Path object that specifies the shape of the contour flange.</summary>
  /// </param>
  /// <param name="Edges">
  ///                 <summary>Optional input Object that specifies the edge(s) to create a contour flange feature on. This can be either an Edge object or an EdgeCollection containing at least one Edge object. If all of the edges of a Face are desired, it is up to you to obtain them from the Face and add them to the collection.
  /// Edges are not needed when a contour flange is created using a distance extent and this argument can be omitted in that case. You will need to call the SetDistanceExtent method to set the distance.</summary>
  ///             </param>
  /// <returns />
  [DispId(151001602)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ContourFlangeDefinition CreateContourFlangeDefinition([MarshalAs(UnmanagedType.Interface), In] Path Path, [MarshalAs(UnmanagedType.Struct), In, Optional] object Edges);
}
