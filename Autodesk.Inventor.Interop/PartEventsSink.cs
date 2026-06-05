// Decompiled with JetBrains decompiler
// Type: Inventor.PartEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("BABF5BAF-9878-11D4-8DE2-0010B541CAA8")]
[ComImport]
public interface PartEventsSink
{
  [DispId(83895553)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSurfaceBodyChanged(
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);
}
