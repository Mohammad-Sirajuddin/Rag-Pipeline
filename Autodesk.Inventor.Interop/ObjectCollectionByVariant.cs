// Decompiled with JetBrains decompiler
// Type: Inventor.ObjectCollectionByVariant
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

/// <summary>Generic collection of weakly-typed objects (IDispatch).</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("FD9487E1-57A9-419B-A365-14323D1B1CD9")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ObjectCollectionByVariant : IEnumerable
{
  [DispId(0)]
  object this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Adds an object to the generic collection.</summary>
  /// <param name="StringIndex">
  ///     <summary>Input String that specifies the index key for the item.</summary>
  /// </param>
  /// <param name="Object">
  ///     <summary>Input Object to add to the collection.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706448 /*0x7F000010*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Add([MarshalAs(UnmanagedType.BStr), In] string StringIndex, [MarshalAs(UnmanagedType.IDispatch), In] object Object);

  /// <summary>Method that removes the specified object from the generic collection.</summary>
  /// <param name="Index">
  ///     <summary>Input Variant value that specifies the index of the object to remove.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706449)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Remove([MarshalAs(UnmanagedType.Struct), In] object Index);
}
