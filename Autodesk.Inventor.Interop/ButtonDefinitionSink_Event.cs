// Decompiled with JetBrains decompiler
// Type: Inventor.ButtonDefinitionSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[ComEventInterface(typeof (ButtonDefinitionSink), typeof (ButtonDefinitionSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface ButtonDefinitionSink_Event
{
  event ButtonDefinitionSink_OnExecuteEventHandler OnExecute;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnExecute([In] ButtonDefinitionSink_OnExecuteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnExecute([In] ButtonDefinitionSink_OnExecuteEventHandler obj0);

  event ButtonDefinitionSink_OnHelpEventHandler OnHelp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnHelp([In] ButtonDefinitionSink_OnHelpEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnHelp([In] ButtonDefinitionSink_OnHelpEventHandler obj0);
}
