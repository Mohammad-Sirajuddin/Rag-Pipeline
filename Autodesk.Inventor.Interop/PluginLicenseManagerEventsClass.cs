// Decompiled with JetBrains decompiler
// Type: Inventor.PluginLicenseManagerEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[ComSourceInterfaces("Inventor.PluginLicenseManagerEventsSink\0\0")]
[DefaultMember("Type")]
[Guid("061D42F2-7082-4AEA-94CC-A1D7344C1E37")]
[ComImport]
public class PluginLicenseManagerEventsClass : 
  PluginLicenseManagerEventsObject,
  PluginLicenseManagerEvents,
  PluginLicenseManagerEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern PluginLicenseManagerEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event PluginLicenseManagerEventsSink_OnLoseLicenseEventHandler OnLoseLicense;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnLoseLicense(
    [In] PluginLicenseManagerEventsSink_OnLoseLicenseEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnLoseLicense(
    [In] PluginLicenseManagerEventsSink_OnLoseLicenseEventHandler obj0);

  public virtual extern event PluginLicenseManagerEventsSink_OnChangeLicenseEventHandler OnChangeLicense;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnChangeLicense(
    [In] PluginLicenseManagerEventsSink_OnChangeLicenseEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnChangeLicense(
    [In] PluginLicenseManagerEventsSink_OnChangeLicenseEventHandler obj0);
}
