// Decompiled with JetBrains decompiler
// Type: Inventor.HighlightSet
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

/// <summary>The HighlightSet object defines a set of objects and an associated color to display them with.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("545F2567-592E-45DA-A262-77BD7E546F7A")]
[ComImport]
public interface HighlightSet : IEnumerable
{
  [DispId(0)]
  object this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of objects in the highlight set.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that removes the specified object from the highlight set.</summary>
  /// <param name="Index">
  ///     <summary>Input value that specifies the object to remove. This can be a Long, which specifies the index within the collection of the item to remove, or it can be the object you wish to remove. This method only removes the object from the highlight set. It does not delete it from the document.</summary>
  /// </param>
  /// <returns />
  [DispId(50366978)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Remove([MarshalAs(UnmanagedType.Struct), In] object Index);

  /// <summary>Method that removes all objects from the highlight set.</summary>
  /// <returns />
  [DispId(50366979)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Clear();

  /// <summary>Method that deletes the HighlightSet object.</summary>
  /// <returns />
  [DispId(50366980)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that adds an entity to the highlight set.</summary>
  /// <param name="Entity">
  ///     <summary>Input Autodesk Inventor object that is valid to be highlighted.</summary>
  /// </param>
  /// <returns />
  [DispId(50366977)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddItem([MarshalAs(UnmanagedType.IDispatch), In] object Entity);

  [DispId(50366981)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetColor(out int Red, out int Green, out int Blue);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50366982)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetColor([In] int Red, [In] int Green, [In] int Blue);

  /// <summary>Gets/Sets the color of the highlight set.</summary>
  [DispId(50366983)]
  Color Color { [DispId(50366983), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50366983), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Adds multiple entities to the highlight set.</summary>
  /// <param name="Entities">
  ///     <summary>Input ObjectCollection that specifies the entities to highlight.</summary>
  /// </param>
  /// <returns />
  [DispId(50366984)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddMultipleItems([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Entities);
}
