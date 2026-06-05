// Decompiled with JetBrains decompiler
// Type: Inventor.PublicationEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("B1DC30D1-7C5F-41F2-A1D9-5D7D4C76C9CA")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface PublicationEventsSink
{
  [DispId(50462593)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnModelingDataUpdate(
    [MarshalAs(UnmanagedType.Interface), In] _PresentationDocument DocumentObject,
    [MarshalAs(UnmanagedType.Interface), In] Publication Publication,
    [In] EventTimingEnum BeforeOrAfter,
    out HandlingCodeEnum HandlingCode);
}
