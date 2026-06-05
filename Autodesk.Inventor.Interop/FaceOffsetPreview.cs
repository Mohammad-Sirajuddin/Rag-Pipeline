// Decompiled with JetBrains decompiler
// Type: Inventor.FaceOffsetPreview
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Face Offset Preview.</summary>
[Guid("FD93BF70-B8C9-4CEE-8AEB-AAC34B534803")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface FaceOffsetPreview
{
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(84015873)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _Preview(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection InputFaces,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [In] bool reverse,
    [In] bool autoFaceChain,
    [In] bool IsOptimized,
    [MarshalAs(UnmanagedType.Struct), In] object ApproxTol,
    [In] FeatureApproximationTypeEnum approxType,
    [MarshalAs(UnmanagedType.Interface)] out SurfaceBodies pBodies);
}
