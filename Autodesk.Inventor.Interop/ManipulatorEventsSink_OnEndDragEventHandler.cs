// Decompiled with JetBrains decompiler
// Type: Inventor.ManipulatorEventsSink_OnEndDragEventHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public delegate void ManipulatorEventsSink_OnEndDragEventHandler(
  [In] ManipulatorElementEnum SelectedManipulatorElement,
  [MarshalAs(UnmanagedType.Struct), In] object DragValue,
  [MarshalAs(UnmanagedType.Interface), In] Matrix ManipulatorTransform,
  [In] EventTimingEnum BeforeOrAfter,
  [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
  out HandlingCodeEnum HandlingCode);
