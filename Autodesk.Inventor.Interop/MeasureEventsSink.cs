// Decompiled with JetBrains decompiler
// Type: Inventor.MeasureEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("3C75ADFE-18C0-42BF-A83D-D0E539BD1F7D")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface MeasureEventsSink
{
  [DispId(50416513)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSelectParameter([MarshalAs(UnmanagedType.Interface), In] Parameter Parameter, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(50416514)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMeasure([In] MeasureTypeEnum MeasureType, [In] double MeasuredValue, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);
}
