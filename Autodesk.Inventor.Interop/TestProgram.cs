// Decompiled with JetBrains decompiler
// Type: Inventor.TestProgram
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Test Program Object.</summary>
[Guid("52D6C08A-B387-4F4C-A2E3-4F3CFFF276CE")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface TestProgram
{
  /// <summary>Gets the name of the test program.</summary>
  [DispId(50380290)]
  string Name { [DispId(50380290), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the description of the test program.</summary>
  [DispId(50380291)]
  string Description { [DispId(50380291), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the full path of the test program.</summary>
  [DispId(50380292)]
  string Path { [DispId(50380292), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(50380289)]
  string Type { [DispId(50380289), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Runs the test program using the given test object and TestIO object. Setting the debug flag, activates the pane in the debugger and sets a breakpoint.</summary>
  /// <param name="TestObject">
  ///     <summary />
  /// </param>
  /// <param name="TestIO">
  ///     <summary />
  /// </param>
  /// <param name="bDebug">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50380294)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Run([MarshalAs(UnmanagedType.IDispatch), In] object TestObject, [MarshalAs(UnmanagedType.Interface), In] TestInputOutput TestIO, [In] bool bDebug);

  /// <summary>Activate the pane in the debugger and optionally set a breakpoint.</summary>
  /// <param name="bDebug">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50380293)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ActivatePane([In] bool bDebug);
}
