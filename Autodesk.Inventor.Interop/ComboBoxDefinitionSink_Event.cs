// Decompiled with JetBrains decompiler
// Type: Inventor.ComboBoxDefinitionSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (ComboBoxDefinitionSink), typeof (ComboBoxDefinitionSink_EventProvider))]
[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface ComboBoxDefinitionSink_Event
{
  event ComboBoxDefinitionSink_OnSelectEventHandler OnSelect;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSelect([In] ComboBoxDefinitionSink_OnSelectEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSelect([In] ComboBoxDefinitionSink_OnSelectEventHandler obj0);

  event ComboBoxDefinitionSink_OnHelpEventHandler OnHelp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnHelp([In] ComboBoxDefinitionSink_OnHelpEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnHelp([In] ComboBoxDefinitionSink_OnHelpEventHandler obj0);
}
