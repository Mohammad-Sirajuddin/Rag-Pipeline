// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsIndexSet
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The GraphicsIndexSet object contains a list of indices. This object can be referenced by any number of graphic primitives to use in defining the list of indices that index into a coordinate set.</summary>
[Guid("9D2A8D7D-D599-4D54-BDE0-586E5E18880D")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface GraphicsIndexSet
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of objects in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property returning the unique id of this GraphicsDataSet.</summary>
  [DispId(50360065)]
  int Id { [DispId(50360065), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that removes a coordinate from the set.</summary>
  /// <param name="Index">
  ///     <summary>Specifies the index you want to remove from the set. All coordinates above the Index will be shifted down. The coordinate set indices are one-based.</summary>
  /// </param>
  /// <returns />
  [DispId(50360066)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Remove([In] int Index);

  /// <summary>Method that deletes the GraphicsDataSet.</summary>
  /// <returns />
  [DispId(50360067)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  [DispId(0)]
  [IndexerName("IndexValue")]
  int this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that adds a new index to the set.</summary>
  /// <param name="Index">
  ///     <summary>Input Long that specifies the position you want this index to be within the set. All indices above the position will be shifted up to make room for this index. Specifying any number greater than the current count of the set will cause the index to become the last in the set. The index set indices are one-based.</summary>
  /// </param>
  /// <param name="IndexValue">
  ///     <summary>Input Long that specifies the index value.</summary>
  /// </param>
  /// <returns />
  [DispId(50361089)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Add([In] int Index, [In] int IndexValue);

  /// <summary>Method that gets all of the indices of the set.</summary>
  /// <param name="IndexValues">
  ///     <summary>Output array of longs that contains the indices of the set. The array is a single dimension array. If the array has been declared undimensioned, this method will redimension its size to be able to contain the complete set of indices. If the array has been dimensioned, it must be large enough to contain the entire set of indices or an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(50361090)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetIndices([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref int[] IndexValues);

  /// <summary>Method that sets all of the indices of the set. This will replace any existing indices currently defined for the set.</summary>
  /// <param name="IndexValues">
  ///     <summary>Input array of longs that contains the indices into a an index set. The array is a single dimension array.</summary>
  /// </param>
  /// <returns />
  [DispId(50361091)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutIndices([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref int[] IndexValues);
}
