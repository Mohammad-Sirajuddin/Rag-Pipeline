// Decompiled with JetBrains decompiler
// Type: Inventor.ClientApplication
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>ClientApplication object. Reserved - for future use.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("CAD5C3C6-C42C-4F1A-A6E2-5D8746198027")]
[ComImport]
public interface ClientApplication
{
  /// <summary>Output application specific data as XML . Reserved - for future use.</summary>
  /// <param name="DocumentName">
  ///     <summary>Reserved - for future use.</summary>
  /// </param>
  /// <param name="ControlData">
  ///     <summary>Reserved - for future use.</summary>
  /// </param>
  /// <param name="OutputData">
  ///     <summary>Reserved - for future use.</summary>
  /// </param>
  /// <param name="Status">
  ///     <summary>Reserved - for future use.</summary>
  /// </param>
  /// <returns />
  [DispId(50399745)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetXMLData(
    [MarshalAs(UnmanagedType.Struct), In] object DocumentName,
    [MarshalAs(UnmanagedType.BStr), In] string ControlData,
    [MarshalAs(UnmanagedType.BStr)] out string OutputData,
    [MarshalAs(UnmanagedType.BStr)] out string Status);

  /// <summary>Read application specific data from XML . Reserved - for future use.</summary>
  /// <param name="DocumentName">
  ///     <summary>Reserved - for future use.</summary>
  /// </param>
  /// <param name="ControlData">
  ///     <summary>Reserved - for future use.</summary>
  /// </param>
  /// <param name="InputData">
  ///     <summary>Reserved - for future use.</summary>
  /// </param>
  /// <param name="Status">
  ///     <summary>Reserved - for future use.</summary>
  /// </param>
  /// <returns />
  [DispId(50399746)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutXMLData([MarshalAs(UnmanagedType.Struct), In] object DocumentName, [MarshalAs(UnmanagedType.BStr), In] string ControlData, [MarshalAs(UnmanagedType.BStr), In] string InputData, [MarshalAs(UnmanagedType.BStr)] out string Status);
}
