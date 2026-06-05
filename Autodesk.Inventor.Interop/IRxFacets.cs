// Decompiled with JetBrains decompiler
// Type: Inventor.IRxFacets
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[Guid("2894395B-1E28-4516-8308-6AD0911B83D5")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[ComConversionLoss]
[ComImport]
public interface IRxFacets : IRxFacetsOld
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new void GetFacets(
    [In] double ChordalHeightTol,
    [In, Out] ref uint pdwNumVertices,
    [Out] IntPtr ppVertices,
    [Out] IntPtr ppNormals,
    [In, Out] ref uint pdwNumFacets,
    [Out] IntPtr ppVertexIndices);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingTolerances([In, Out] ref uint pdwNumTols, [Out] IntPtr ppTols);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingFacets(
    [In] double ChordalHeightTol,
    [In, Out] ref uint pdwNumVertices,
    [Out] IntPtr ppVertices,
    [Out] IntPtr ppNormals,
    [In, Out] ref uint pdwNumFacets,
    [Out] IntPtr ppVertexIndices);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingFacetsAndTextureMap(
    [In] double ChordalHeightTol,
    [In, Out] ref uint pdwNumVertices,
    [Out] IntPtr ppVertices,
    [Out] IntPtr ppNormals,
    [In, Out] ref uint pdwNumFacets,
    [Out] IntPtr ppVertexIndices,
    [Out] IntPtr ppTextureCoordinates);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CalculateFacetsAndTextureMap(
    [In] double ChordalHeightTol,
    [In, Out] ref uint pdwNumVertices,
    [Out] IntPtr ppVertices,
    [Out] IntPtr ppNormals,
    [In, Out] ref uint pdwNumFacets,
    [Out] IntPtr ppVertexIndices,
    [Out] IntPtr ppTextureCoordinates);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CalculateFacetsWithOptions(
    [In] double ChordalTolerance,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    [In, Out] ref uint VertexCount,
    [In, Out] ref uint FacetCount,
    [Out] IntPtr VertexCoordinates,
    [Out] IntPtr NormalVectors,
    [Out] IntPtr VertexIndices,
    [Out] IntPtr TextureCoordinates);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingFacetsAndTextureMap2(
    [In] double ChordalTolerance,
    [In, Out] ref uint VertexCount,
    [In, Out] ref uint FacetCount,
    [In, Out] ref uint FaceCount,
    [Out] IntPtr VertexCoordinates,
    [Out] IntPtr NormalVectors,
    [Out] IntPtr VertexIndices,
    [Out] IntPtr TextureCoordinates,
    [Out] IntPtr IndexCountPerFace);
}
