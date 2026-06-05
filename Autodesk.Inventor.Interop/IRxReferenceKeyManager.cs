// Decompiled with JetBrains decompiler
// Type: Inventor.IRxReferenceKeyManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("5DF86028-6B16-11D3-B794-0060B0F159EF")]
[ComConversionLoss]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComImport]
public interface IRxReferenceKeyManager
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CreateKeyContext(out uint phKeyContext);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveKeyContext([In] uint hKeyContext, [MarshalAs(UnmanagedType.Interface), In] IStream pKeyContextStream);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void LoadKeyContext(out uint phKeyContext, [MarshalAs(UnmanagedType.Interface), In] IStream pKeyContextStream);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void BindKeyToInterface(
    [In] uint hKeyContext,
    [In] ref Guid ObjectInterfaceIID,
    [In] uint dwKeySize,
    [In] ref byte pKey,
    out IntPtr ppPrimaryMatch,
    out SolutionNatureEnum pMatchType,
    [MarshalAs(UnmanagedType.Interface), In, Out] ref IEnumUnknown ppAllMatches);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void BindTransientKeyToInterface(
    [In] ref Guid ObjectInterfaceIID,
    [In] int TransientKey,
    out IntPtr ppMatch);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTransientKeyFromKey(
    [In] uint hKeyContext,
    [In] uint dwKeySize,
    [In] ref byte pKey,
    out int pPrimaryTransientKey,
    out SolutionNatureEnum pMatchType,
    [In, Out] ref uint pdwNumMatches,
    [In, Out] IntPtr ppAllMatches);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  IntPtr GetKeyFromTransientKey([In] int TransientKey, [In] uint hKeyContext, [In, Out] ref uint pdwKeySize);
}
