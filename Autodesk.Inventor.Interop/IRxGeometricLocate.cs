// Decompiled with JetBrains decompiler
// Type: Inventor.IRxGeometricLocate
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("5DF86015-6B16-11D3-B794-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[ComImport]
public interface IRxGeometricLocate
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PointLocate(
    [ComAliasName("Inventor.BoreLineStruct"), In] ref BoreLineStruct pBoreline,
    [In] uint dwNumTypes,
    [In] ref Guid pTypes,
    [MarshalAs(UnmanagedType.Interface)] out IRxEnumReferenceKeys ppEnumReferenceKey);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShapeLocate(
    [ComAliasName("Inventor.SelectPrismStruct"), In] ref SelectPrismStruct pShape,
    [In] uint dwNumTypes,
    [In] ref Guid pTypes,
    [MarshalAs(UnmanagedType.Interface)] out IRxEnumReferenceKeys ppEnumReferenceKey);
}
