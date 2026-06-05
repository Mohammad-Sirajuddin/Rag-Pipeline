// Decompiled with JetBrains decompiler
// Type: Inventor.VbaApplication
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The VBAApplication object represents the currently available VBA application.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("71A0E8AF-8F3E-485D-BB40-7C98163F9C14")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface VbaApplication
{
  /// <summary>Gets the VBA application interface.</summary>
  [DispId(50334209 /*0x03000A01*/)]
  Application ThisApplication { [DispId(50334209 /*0x03000A01*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the VBA InventorServer interface.</summary>
  [DispId(50334210 /*0x03000A02*/)]
  InventorServer ThisServer { [DispId(50334210 /*0x03000A02*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
