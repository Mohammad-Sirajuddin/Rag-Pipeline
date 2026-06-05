// Decompiled with JetBrains decompiler
// Type: Inventor.TransactionEventsSink_OnRedoEventHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public delegate void TransactionEventsSink_OnRedoEventHandler(
  [MarshalAs(UnmanagedType.Interface), In] Transaction TransactionObject,
  [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
  [In] EventTimingEnum BeforeOrAfter,
  out HandlingCodeEnum HandlingCode);
