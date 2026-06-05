// Decompiled with JetBrains decompiler
// Type: Inventor.NameValueMap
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

/// <summary>The NameValueMap object. This object provides context-specific information, usually the context in which an event occurred. For more information, see the Event Context Information article in the overview section.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("6BA435DD-BBD6-11D4-8DE6-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface NameValueMap : IEnumerable
{
  /// <summary>Add a value associated to the specified key name.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies the name of the key.</summary>
  /// </param>
  /// <param name="Value">
  ///     <summary>Input Variant value that specifies the value of the attribute.</summary>
  /// </param>
  /// <returns />
  [DispId(50351105)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Add([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.Struct), In] object Value);

  [DispId(50351106)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object get_Value([MarshalAs(UnmanagedType.BStr), In] string Name);

  [DispId(50351106)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_Value([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.Struct), In] object _param2);

  /// <summary>Property that returns the count of name - value pairs in the map.</summary>
  [DispId(50351107)]
  int Count { [DispId(50351107), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50351108)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object get_Item([MarshalAs(UnmanagedType.Struct), In] object Index);

  [DispId(50351109)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string get_Name([In] int Index);

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Removes all objects from the map.</summary>
  /// <returns />
  [DispId(50351110)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Clear();

  /// <summary>Removes the specified object from the map.</summary>
  /// <param name="Index">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50351111)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Remove([MarshalAs(UnmanagedType.Struct), In] object Index);

  /// <summary>Insert a name value pair into the name value map with specified location.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies the name of the key.</summary>
  /// </param>
  /// <param name="Value">
  ///     <summary>Input Variant value that specifies the value of the attribute.</summary>
  /// </param>
  /// <param name="TargetIndex">
  ///     <summary>Optional input an index that specifies the existing name value pair next to which the new name value pair will be inserted. This can either be a numeric value indicating the index of an existing name value pair, or it can be a string indicating the name of an existing name value pair in the NameValueMap. If this is not specified, the new name value pair will be added at the end.</summary>
  /// </param>
  /// <param name="InsertBefore">
  ///     <summary>Optional input Boolean indicating if the name value pair should be inserted before or after the target index. If not specified, a default value of True is used. This argument is ignored if the value of TargetIndex is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50351112)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Insert([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.Struct), In] object Value, [MarshalAs(UnmanagedType.Struct), In, Optional] object TargetIndex, [In] bool InsertBefore = true);
}
