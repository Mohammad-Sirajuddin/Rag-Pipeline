// Decompiled with JetBrains decompiler
// Type: Inventor.DSServer
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>DSServer object.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[Guid("457D2D49-6354-461E-AE0F-2C42B371D313")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DSServer
{
  /// <summary>Returns the DynamicSimulations associated with the provided Inventor part or assembly component definition.</summary>
  /// <param name="ComponentDefinition">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50437121)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DynamicSimulations GetDynamicSimulations([MarshalAs(UnmanagedType.Interface), In] ComponentDefinition ComponentDefinition);

  /// <summary>Get test data.</summary>
  /// <param name="DocumentName">
  ///     <summary />
  /// </param>
  /// <param name="ControlData">
  ///     <summary />
  /// </param>
  /// <param name="OutputData">
  ///     <summary />
  /// </param>
  /// <param name="Status">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50437122)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetXMLData(
    [MarshalAs(UnmanagedType.Struct), In] object DocumentName,
    [MarshalAs(UnmanagedType.BStr), In] string ControlData,
    [MarshalAs(UnmanagedType.BStr)] out string OutputData,
    [MarshalAs(UnmanagedType.BStr)] out string Status);
}
