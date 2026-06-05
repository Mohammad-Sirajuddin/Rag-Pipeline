// Decompiled with JetBrains decompiler
// Type: Inventor.SelectSet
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

/// <summary>The SelectSet object acts as a container for all of the objects that are currently selected using the Select command. See the article in the overviews section.</summary>
[Guid("189559A8-0C9B-4F77-93E9-8330AAAD7943")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SelectSet : IEnumerable
{
  [DispId(0)]
  object this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of objects in the select set.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that adds an entity to the select set.</summary>
  /// <param name="Entity">
  ///     <summary>Input Autodesk Inventor object that is valid to be selected. This method will fail in the case where an unselectable object is provided. For example, you can't select a Document or Matrix object.</summary>
  /// </param>
  /// <returns />
  [DispId(50366465)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Select([MarshalAs(UnmanagedType.IDispatch), In] object Entity);

  /// <summary>Method that removes the specified object from the select set.</summary>
  /// <param name="Index">
  ///     <summary>Input value that specifies the object to remove. This can be a Long which specifies the index within the collection of the item to remove, or it can be the object you wish to remove. This only removes the object from the select set. It does not delete it from the document.</summary>
  /// </param>
  /// <returns />
  [DispId(50366467)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Remove([MarshalAs(UnmanagedType.Struct), In] object Index);

  /// <summary>Method that removes all objects from the select set.</summary>
  /// <returns />
  [DispId(50366468)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Clear();

  /// <summary>Method that deletes all deletable objects in the select set. This is the equivalent of the Delete command. Not all objects that are selectable can be deleted. For example, you can select an edge, but it cannot be deleted. Any undeletable objects in the select set are ignored.</summary>
  /// <returns />
  [DispId(50366469)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Adds multiple entities to the select set.</summary>
  /// <param name="Entities">
  ///     <summary>Object collection of entities to add to the set.</summary>
  /// </param>
  /// <returns />
  [DispId(50366471)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SelectMultiple([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Entities);
}
