// Decompiled with JetBrains decompiler
// Type: Inventor.IRxStrokes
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
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[ComConversionLoss]
[Guid("DAEA25A5-513E-41CA-BB8F-8E88B507C52E")]
[ComImport]
public interface IRxStrokes : IRxStrokesOld
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  new void GetStrokes(
    [In] double ChordalHeightTol,
    [In, Out] ref uint pdwNumVertices,
    [Out] IntPtr ppVertices,
    [In, Out] ref uint pdwNumSegments,
    [Out] IntPtr ppVertexIndices);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingTolerances([In, Out] ref uint pdwNumTols, [Out] IntPtr ppTols);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetExistingStrokes(
    [In] double ChordalHeightTol,
    [In, Out] ref uint pdwNumVertices,
    [Out] IntPtr ppVertices,
    [In, Out] ref uint pdwNumPolyLines,
    [Out] IntPtr ppPolyLineLengths);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CalculateStrokesWithOptions(
    [In] double ChordalTolerance,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    [In, Out] ref uint VertexCount,
    [Out] IntPtr VertexCoordinates,
    [In, Out] ref uint PolylineCount,
    [Out] IntPtr PolylineLengths);
}
