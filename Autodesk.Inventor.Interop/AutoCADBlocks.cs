// Decompiled with JetBrains decompiler
// Type: Inventor.AutoCADBlocks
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

/// <summary>The AutoCADBlocks collection object provides access to the instances of the blocks on a specific sheet. It also provides the ability to place blocks onto a sheet.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("50DE4356-9814-490A-8932-18E72420930E")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface AutoCADBlocks : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  AutoCADBlock this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that places an AutoCAD block onto the sheet.</summary>
  /// <param name="Definition">
  ///     <summary>AutoCADBlockDefinition object to use for placing the block.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Point2d that specifies the location on the sheet to place the block instance.</summary>
  /// </param>
  /// <param name="Rotation">
  ///     <summary>Optional input double that specifies the rotation angle in radians.</summary>
  /// </param>
  /// <param name="Scale">
  ///     <summary>Optional input double that specifies the scale.</summary>
  /// </param>
  /// <param name="PromptStrings">
  ///     <summary>Optional input array of strings to use as input for prompted text fields that my be present in the block definition.</summary>
  /// </param>
  /// <param name="Static">
  ///     <summary>Optional input Boolean that indicates whether to show the scale and rotation grip points on the block. If True, the grip points are disabled. If not specified, a value of False is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117495553)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AutoCADBlock Add(
    [MarshalAs(UnmanagedType.Interface), In] AutoCADBlockDefinition Definition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d Position,
    [In] double Rotation = 0.0,
    [In] double Scale = 1.0,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PromptStrings,
    [In] bool Static = false);
}
