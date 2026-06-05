// Decompiled with JetBrains decompiler
// Type: Inventor.DocumentSubTypeHandlerClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("66D547CF-949A-4B31-BC1B-AF002DC97D2B")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComSourceInterfaces("Inventor.DocumentSubTypeHandlerEventsSink\0\0")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class DocumentSubTypeHandlerClass : 
  DocumentSubTypeHandlerObject,
  DocumentSubTypeHandler,
  DocumentSubTypeHandlerEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern DocumentSubTypeHandlerClass();

  [DispId(2130706435 /*0x7F000003*/)]
  public virtual extern ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50376450)]
  public virtual extern string ApplicationName { [DispId(50376450), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50376450), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50376451)]
  public virtual extern EnvironmentBase DefaultEnvironment { [DispId(50376451), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50376455)]
  public virtual extern string DocumentSubTypeID { [DispId(50376455), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(50376456)]
  public virtual extern bool UserChangeable { [DispId(50376456), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50376456), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  public virtual extern event DocumentSubTypeHandlerEventsSink_OnChangeTypeEventHandler OnChangeType;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnChangeType(
    [In] DocumentSubTypeHandlerEventsSink_OnChangeTypeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnChangeType(
    [In] DocumentSubTypeHandlerEventsSink_OnChangeTypeEventHandler obj0);
}
