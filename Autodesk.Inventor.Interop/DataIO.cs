// Decompiled with JetBrains decompiler
// Type: Inventor.DataIO
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Generic object that handles input and output of formatted data. IDataObject-style functionality that's IDispatch-compatible and simplified.</summary>
[Guid("FBCADB33-9CBE-11D3-B799-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DataIO
{
  /// <summary>Writes out the contents of the supporting object in the specified format onto a file.</summary>
  /// <param name="Format">
  ///     <summary>Input String that specifies the format of the data to be written to the file.</summary>
  /// </param>
  /// <param name="FileName">
  ///     <summary>Input String that specifies the name of the file to write the data to.</summary>
  /// </param>
  /// <returns />
  [DispId(6401)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void WriteDataToFile([MarshalAs(UnmanagedType.BStr), In] string Format, [MarshalAs(UnmanagedType.BStr), In] string FileName);

  /// <summary>Writes out the contents of the supporting object in the specified format onto a Stream (IStream). If once-dereferenced Stream pointer is NULL, then a Stream is allocated and must be 'Release-d()' by caller.</summary>
  /// <param name="Format">
  ///     <summary>Input String that specifies the format of the data to be written to the stream.</summary>
  /// </param>
  /// <param name="Stream">
  ///     <summary>Input/output object from which to read the formatted data.</summary>
  /// </param>
  /// <returns />
  [DispId(6402)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void WriteDataToStream([MarshalAs(UnmanagedType.BStr), In] string Format, [MarshalAs(UnmanagedType.IUnknown), In, Out] ref object Stream);

  /// <summary>Reads in the specifically formatted contents of a file into the supporting object.</summary>
  /// <param name="Format">
  ///     <summary>Input String that specifies the format of the data to be read from the file.</summary>
  /// </param>
  /// <param name="FileName">
  ///     <summary>Input String that specifies the name of the file to read the data from.</summary>
  /// </param>
  /// <returns />
  [DispId(6403)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ReadDataFromFile([MarshalAs(UnmanagedType.BStr), In] string Format, [MarshalAs(UnmanagedType.BStr), In] string FileName);

  /// <summary>Reads in the specifically formatted contents of a Stream (IStream) into the supporting object.</summary>
  /// <param name="Format">
  ///     <summary>Input String that specifies the format of the data to be read from the stream.</summary>
  /// </param>
  /// <param name="Stream">
  ///     <summary>Input/output object from which to read the formatted data.</summary>
  /// </param>
  /// <returns />
  [DispId(6404)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ReadDataFromStream([MarshalAs(UnmanagedType.BStr), In] string Format, [MarshalAs(UnmanagedType.IUnknown), In] object Stream);

  /// <summary>Obtains all the formats that can be output, paired with the storage-mediums into which they can possibly be presented.</summary>
  /// <param name="Formats">
  ///     <summary>Input/output String that specifies all of the formats accepted by the method.</summary>
  /// </param>
  /// <param name="StorageTypes">
  ///     <summary>Input/output that specifies storage-media on which specific formats can be saved.</summary>
  /// </param>
  /// <returns />
  [DispId(6405)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetOutputFormats([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Formats, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref StorageTypeEnum[] StorageTypes);

  /// <summary>Obtains all the formats that can be accepted, paired with the storage-mediums on which they can possibly be received.</summary>
  /// <param name="Formats">
  ///     <summary>Input/output String that specifies all of the formats accepted by the method.</summary>
  /// </param>
  /// <param name="StorageTypes">
  ///     <summary>Input/output that specifies storage-media on which specific formats can be saved.</summary>
  /// </param>
  /// <returns />
  [DispId(6406)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetInputFormats([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR), In, Out] ref string[] Formats, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref StorageTypeEnum[] StorageTypes);
}
