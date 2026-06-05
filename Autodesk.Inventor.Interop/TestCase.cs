// Decompiled with JetBrains decompiler
// Type: Inventor.TestCase
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Test Case Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3588F0A6-950E-402A-BFB1-C0ECB1B2EE44")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface TestCase
{
  /// <summary>Gets the name of the test case.</summary>
  [DispId(50379778)]
  string Name { [DispId(50379778), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the description of the test case.</summary>
  [DispId(50379779)]
  string Description { [DispId(50379779), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the associated Test program object.</summary>
  [DispId(50379784)]
  TestProgram Program { [DispId(50379784), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the full path of the test case.</summary>
  [DispId(50379780)]
  string Path { [DispId(50379780), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Runs the associated test program with the given inputs and returns the result object.</summary>
  /// <param name="ResultName">
  ///     <summary />
  /// </param>
  /// <param name="bDebug">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50379777)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TestResult Run([MarshalAs(UnmanagedType.BStr), In] string ResultName = "Regression", [In] bool bDebug = true);

  /// <summary>Gets the collection of all the results of the test case.</summary>
  [DispId(50379781)]
  TestResults TestResults { [DispId(50379781), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the inputs as XML string.</summary>
  [DispId(50379782)]
  string TestInputs { [DispId(50379782), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the basline result object.</summary>
  [DispId(50379783)]
  TestResult Baseline { [DispId(50379783), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
