// Decompiled with JetBrains decompiler
// Type: Inventor.CameraEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("839AA92C-F073-4BB6-9657-51061150E17C")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface CameraEventsSink
{
  [DispId(50435457)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnCameraChange([MarshalAs(UnmanagedType.Interface), In] View View, [In] EventTimingEnum BeforeOrAfter, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);
}
