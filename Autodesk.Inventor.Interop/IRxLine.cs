// Decompiled with JetBrains decompiler
// Type: Inventor.IRxLine
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("CB69F163-558E-11D3-B793-0060B0F159EF")]
[ComImport]
public interface IRxLine
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetLineData([MarshalAs(UnmanagedType.LPArray, SizeConst = 3), Out] double[] pRootPoint, [MarshalAs(UnmanagedType.LPArray, SizeConst = 3), Out] double[] pDirection);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutLineData([MarshalAs(UnmanagedType.LPArray, SizeConst = 3), In] double[] pRootPoint, [MarshalAs(UnmanagedType.LPArray, SizeConst = 3), In] double[] pDirection);

  [DispId(67111939 /*0x04000C03*/)]
  IRxPoint RootPoint { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(67111940 /*0x04000C04*/)]
  IRxUnitVector Direction { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(67111941 /*0x04000C05*/)]
  IRxCurveEvaluator Evaluator { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
