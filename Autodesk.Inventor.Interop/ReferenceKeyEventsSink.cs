// Decompiled with JetBrains decompiler
// Type: Inventor.ReferenceKeyEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("4DA70A52-6AE0-4674-95A6-6D7E563CD589")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ReferenceKeyEventsSink
{
  [DispId(50443137)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnBindKeyToObject(
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey,
    [MarshalAs(UnmanagedType.IDispatch), In] object Document,
    [MarshalAs(UnmanagedType.IDispatch), In, Out] ref object Object,
    out SolutionNatureEnum MatchType,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    [In, Out] ref HandlingCodeEnum HandlingCode);
}
