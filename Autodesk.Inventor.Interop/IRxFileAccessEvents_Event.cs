// Decompiled with JetBrains decompiler
// Type: Inventor.IRxFileAccessEvents_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (IRxFileAccessEvents), typeof (IRxFileAccessEvents_EventProvider))]
[ComVisible(false)]
public interface IRxFileAccessEvents_Event
{
  event IRxFileAccessEvents_OnFileResolutionEventHandler OnFileResolution;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileResolution(
    [In] IRxFileAccessEvents_OnFileResolutionEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileResolution(
    [In] IRxFileAccessEvents_OnFileResolutionEventHandler obj0);

  event IRxFileAccessEvents_OnFileDirtyEventHandler OnFileDirty;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnFileDirty([In] IRxFileAccessEvents_OnFileDirtyEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnFileDirty([In] IRxFileAccessEvents_OnFileDirtyEventHandler obj0);
}
