// Decompiled with JetBrains decompiler
// Type: Inventor.PublisherServer
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>PublisherServer Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("A8B09AA7-B712-47AC-B188-00B659E84903")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface PublisherServer
{
  [DispId(134229761)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetXMLData(
    [MarshalAs(UnmanagedType.Struct), In] object DocumentName,
    [MarshalAs(UnmanagedType.BStr), In] string ControlData,
    [MarshalAs(UnmanagedType.BStr)] out string OutputData,
    [MarshalAs(UnmanagedType.BStr)] out string Status);

  [DispId(134229762)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PresentationScene GetActivePresentationScene([MarshalAs(UnmanagedType.Interface), In] _PresentationDocument Document);

  [DispId(134229763)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  PresentationScenes GetPresentationScenes([MarshalAs(UnmanagedType.Interface), In] _PresentationDocument Document);

  [DispId(134229764)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetStoryboardName(
    [MarshalAs(UnmanagedType.Interface), In] _PresentationDocument Document,
    [MarshalAs(UnmanagedType.BStr), In] string publicationInternalName,
    [In] int StoryboardId);
}
