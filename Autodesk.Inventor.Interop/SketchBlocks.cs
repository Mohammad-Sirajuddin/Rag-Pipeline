// Decompiled with JetBrains decompiler
// Type: Inventor.SketchBlocks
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

/// <summary>The SketchBlocks collection object provides access to all sketch block instances within a sketch and provides methods to create additional block instances.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("A9C5B884-2122-4DBB-A94E-EB75ED78A160")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface SketchBlocks : IEnumerable
{
  [DispId(0)]
  SketchBlock this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a sketch block instance using existing sketch objects. A sketch block definition is implicitly created. The newly created SketchBlock object is returned.</summary>
  /// <param name="SketchObjects">
  ///     <summary>Input ObjectCollection that specifies the sketch entities to create the sketch block from. The collection can contain SketchEntity, (other) SketchBlock, SketchImage and TextBox objects.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Optional input String that specifies a name for the sketch block definition. If not provided, the name is automatically generated.</summary>
  /// </param>
  /// <param name="InsertionPoint">
  ///     <summary>Optional input Point2d object that specifies the insertion point for the sketch block. The insertion sketch point is created in space and no constraints are created on the insertion point. The insertion point can be retrieved using SketchBlockDefinition.InsertionPoint property and constraints can be added to it. If not specified, a default insertion point is chosen.</summary>
  /// </param>
  /// <returns />
  [DispId(84006657)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchBlock Add([MarshalAs(UnmanagedType.Interface), In] ObjectCollection SketchObjects, [MarshalAs(UnmanagedType.BStr), In] string Name = "", [MarshalAs(UnmanagedType.Struct), In, Optional] object InsertionPoint);

  /// <summary>Method that creates a sketch block instance based on the \input definition. The newly created SketchBlock object is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Input SketchBlockDefinition that specifies the definition to create the instance from.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Input Point2d object that specifies the placement point for the block in sketch space. The block is placed such that the insertion point of the sketch block definition coincides with this point.</summary>
  /// </param>
  /// <returns />
  [DispId(84006658)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SketchBlock AddByDefinition([MarshalAs(UnmanagedType.Interface), In] SketchBlockDefinition Definition, [MarshalAs(UnmanagedType.Interface), In] Point2d Position);
}
