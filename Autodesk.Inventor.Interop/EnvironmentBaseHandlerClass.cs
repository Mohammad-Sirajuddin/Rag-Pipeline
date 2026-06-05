// Decompiled with JetBrains decompiler
// Type: Inventor.EnvironmentBaseHandlerClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.EnvironmentBaseHandlerEventsSink\0\0")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
[Guid("6947535C-49CA-43FC-8B6D-95ACFE104275")]
[ComImport]
public class EnvironmentBaseHandlerClass : 
  EnvironmentBaseHandlerObject,
  EnvironmentBaseHandler,
  EnvironmentBaseHandlerEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern EnvironmentBaseHandlerClass();

  [DispId(2130706435 /*0x7F000003*/)]
  public virtual extern ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50374913)]
  public virtual extern EnvironmentBase EnvironmentBase { [DispId(50374913), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  public virtual extern event EnvironmentBaseHandlerEventsSink_OnActivateEventHandler OnActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivate(
    [In] EnvironmentBaseHandlerEventsSink_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivate(
    [In] EnvironmentBaseHandlerEventsSink_OnActivateEventHandler obj0);

  public virtual extern event EnvironmentBaseHandlerEventsSink_OnDeactivateEventHandler OnDeactivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDeactivate(
    [In] EnvironmentBaseHandlerEventsSink_OnDeactivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDeactivate(
    [In] EnvironmentBaseHandlerEventsSink_OnDeactivateEventHandler obj0);
}
