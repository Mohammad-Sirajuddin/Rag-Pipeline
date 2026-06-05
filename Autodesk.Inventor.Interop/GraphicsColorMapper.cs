// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsColorMapper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The GraphicsColorMapper object maps scalar values to colors. Use methods provided on the object to define the scalar values and colors. The same object can be used to define the mapping for multiple graphics primitives using the ColorMapper property on the primitives.</summary>
[Guid("AFA9F4D2-A1D8-42C3-8BFA-994FFAB1BEA4")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface GraphicsColorMapper
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(84000513)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Color get_Color([In] int Index);

  [DispId(84000513)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_Color([In] int Index, [MarshalAs(UnmanagedType.Interface), In] Color _param2);

  /// <summary>Property that returns the number of colors defined within the set.</summary>
  [DispId(84000514)]
  int ColorCount { [DispId(84000514), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that deletes the GraphicsColorMapper object.</summary>
  /// <returns />
  [DispId(84000515)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that gets all of the colors in the map.</summary>
  /// <param name="Colors">
  ///     <summary>Output array of bytes that contains the values of the colors. The array is a single dimension array containing sequential red, green, and blue values. If the array has been declared undimensioned, this method will redimension its size to be able to contain the complete set of colors. If the array has been dimensioned, it must be large enough to contain the entire set of colors or an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(84000516)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetColors([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] Colors);

  /// <summary>Method that gets all of the values in the map.</summary>
  /// <param name="Values">
  ///     <summary>Output array of Doubles that contains the values in the map. The array is a single dimension array containing the scalar values. If the array has been declared undimensioned, this method will redimension its size to be able to contain the complete set of values. If the array has been dimensioned, it must be large enough to contain the entire set of values or an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(84000517)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetValues([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In, Out] ref double[] Values);

  [DispId(84000518)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Color get_MappedColor([In] double Value);

  [DispId(84000519)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutColors([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In] ref byte[] Colors);

  [DispId(84000520)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutValues([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8), In] ref double[] Values);

  [DispId(84000521)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double get_Value([In] int Index);

  [DispId(84000521)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void set_Value([In] int Index, [In] double _param2);

  /// <summary>Property that returns the number of values defined within the set.</summary>
  [DispId(84000522)]
  int ValueCount { [DispId(84000522), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
