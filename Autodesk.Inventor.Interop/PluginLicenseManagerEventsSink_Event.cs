// Decompiled with JetBrains decompiler
// Type: Inventor.PluginLicenseManagerEventsSink_Event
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
[ComEventInterface(typeof (PluginLicenseManagerEventsSink), typeof (PluginLicenseManagerEventsSink_EventProvider))]
public interface PluginLicenseManagerEventsSink_Event
{
  event PluginLicenseManagerEventsSink_OnLoseLicenseEventHandler OnLoseLicense;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnLoseLicense(
    [In] PluginLicenseManagerEventsSink_OnLoseLicenseEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnLoseLicense(
    [In] PluginLicenseManagerEventsSink_OnLoseLicenseEventHandler obj0);

  event PluginLicenseManagerEventsSink_OnChangeLicenseEventHandler OnChangeLicense;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnChangeLicense(
    [In] PluginLicenseManagerEventsSink_OnChangeLicenseEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnChangeLicense(
    [In] PluginLicenseManagerEventsSink_OnChangeLicenseEventHandler obj0);
}
