// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsNormalSet
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The GraphicsNormalSet object contains a list of normals. This object can be referenced by any number of graphic primitives to help define the normals to be used when rendering.</summary>
[Guid("D8297E9E-DD8B-4C8D-9271-186CAE8E00C1")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface GraphicsNormalSet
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
  [IndexerName("Normal")]
  UnitVector this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that adds a new normal to the set.</summary>
  /// <param name="Index">
  ///     <summary>Specifies the position you want this normal to have within the set. All normals above the position will be shifted up to make room for this normal. Specifying any number greater than the current count of the set will cause the normal to become the last in the set. The normal set indices are one-based, meaning the first normal in the set has an index of one.</summary>
  /// </param>
  /// <param name="Normal">
  ///     <summary>Input object that specifies the normal to add to the set.</summary>
  /// </param>
  /// <returns />
  [DispId(50360577)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Add([In] int Index, [MarshalAs(UnmanagedType.Interface), In] UnitVector Normal);

  /// <summary>Method that gets all of the normals of the set.</summary>
  /// <param name="Normals">
  ///     <summary>Input/output array of Doubles that contains the x-y-z values of the normals. The array is a single dimension array containing sequential x, y, and z values. If the array has been declared undimensioned, this method will redimension its size to be able to contain the complete set of normals. If the array has been dimensioned, it must be large enough to contain the entire set of normals or an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(50360578)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetNormals([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Normals);

  /// <summary>Method that sets all of the normals of the set. This will replace any existing normals currently defined for the set.</summary>
  /// <param name="Normals">
  ///     <summary>Input/output array of Doubles that contains the x-y-z values of the normals. The array is a single dimension array containing sequential x, y, and z values.</summary>
  /// </param>
  /// <returns />
  [DispId(50360579)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutNormals([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Normals);
}
