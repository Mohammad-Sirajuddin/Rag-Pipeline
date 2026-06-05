// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserNodeDefinitionSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (BrowserNodeDefinitionSink), typeof (BrowserNodeDefinitionSink_EventProvider))]
[ComVisible(false)]
public interface BrowserNodeDefinitionSink_Event
{
  event BrowserNodeDefinitionSink_OnLabelEditEventHandler OnLabelEdit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnLabelEdit(
    [In] BrowserNodeDefinitionSink_OnLabelEditEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnLabelEdit(
    [In] BrowserNodeDefinitionSink_OnLabelEditEventHandler obj0);
}
