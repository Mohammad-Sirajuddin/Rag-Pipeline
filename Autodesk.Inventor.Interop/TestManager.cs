// Decompiled with JetBrains decompiler
// Type: Inventor.TestManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Test Manager Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("369933DF-0F63-46AA-919B-17C91F385C9E")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface TestManager
{
  /// <summary>Gets the collection of test cases.</summary>
  [DispId(50379267)]
  TestCases TestCases { [DispId(50379267), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50379268)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TestPrograms get_TestPrograms([MarshalAs(UnmanagedType.BStr), In] string TestProgramType);

  /// <summary>Locations for test files for running test cases.</summary>
  [DispId(50379266)]
  TestConfiguration TestConfiguration { [DispId(50379266), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50379269)]
  object TestHost { [DispId(50379269), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  [DispId(50379270)]
  object TestObject { [DispId(50379270), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Get a wrapper object for an enum type by name.</summary>
  /// <param name="EnumNameType">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50379271)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EnumType GetEnumType([MarshalAs(UnmanagedType.BStr), In] string EnumNameType);

  [DispId(50379272)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TestInputOutput CreateTestIO();
}
