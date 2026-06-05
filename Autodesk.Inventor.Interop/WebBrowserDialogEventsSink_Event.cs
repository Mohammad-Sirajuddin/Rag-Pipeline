// Decompiled with JetBrains decompiler
// Type: Inventor.WebBrowserDialogEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (WebBrowserDialogEventsSink), typeof (WebBrowserDialogEventsSink_EventProvider))]
public interface WebBrowserDialogEventsSink_Event
{
  event WebBrowserDialogEventsSink_OnCloseEventHandler OnClose;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnClose(
    [In] WebBrowserDialogEventsSink_OnCloseEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnClose(
    [In] WebBrowserDialogEventsSink_OnCloseEventHandler obj0);

  event WebBrowserDialogEventsSink_OnHelpEventHandler OnHelp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnHelp([In] WebBrowserDialogEventsSink_OnHelpEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnHelp([In] WebBrowserDialogEventsSink_OnHelpEventHandler obj0);
}
