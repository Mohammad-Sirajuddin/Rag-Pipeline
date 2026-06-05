// Decompiled with JetBrains decompiler
// Type: Inventor.ModelStateEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.ModelStateEventsSink\0\0")]
[Guid("F0113FA2-8F6A-4D68-9303-D23BB47B871B")]
[ClassInterface(ClassInterfaceType.None)]
[DefaultMember("Type")]
[ComImport]
public class ModelStateEventsClass : 
  ModelStateEventsObject,
  ModelStateEvents,
  ModelStateEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern ModelStateEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event ModelStateEventsSink_OnDeleteModelStateEventHandler OnDeleteModelState;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDeleteModelState(
    [In] ModelStateEventsSink_OnDeleteModelStateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDeleteModelState(
    [In] ModelStateEventsSink_OnDeleteModelStateEventHandler obj0);

  public virtual extern event ModelStateEventsSink_OnNewModelStateEventHandler OnNewModelState;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewModelState(
    [In] ModelStateEventsSink_OnNewModelStateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewModelState(
    [In] ModelStateEventsSink_OnNewModelStateEventHandler obj0);

  public virtual extern event ModelStateEventsSink_OnActivateModelStateEventHandler OnActivateModelState;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateModelState(
    [In] ModelStateEventsSink_OnActivateModelStateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateModelState(
    [In] ModelStateEventsSink_OnActivateModelStateEventHandler obj0);
}
