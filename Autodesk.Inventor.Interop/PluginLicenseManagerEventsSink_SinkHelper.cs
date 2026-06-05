// Decompiled with JetBrains decompiler
// Type: Inventor.PluginLicenseManagerEventsSink_SinkHelper
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ClassInterface(ClassInterfaceType.None)]
public sealed class PluginLicenseManagerEventsSink_SinkHelper : PluginLicenseManagerEventsSink
{
  public PluginLicenseManagerEventsSink_OnLoseLicenseEventHandler m_OnLoseLicenseDelegate;
  public PluginLicenseManagerEventsSink_OnChangeLicenseEventHandler m_OnChangeLicenseDelegate;
  public int m_dwCookie;

  public virtual void OnLoseLicense(
    [In] EventTimingEnum obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnLoseLicenseDelegate == null)
      return;
    this.m_OnLoseLicenseDelegate(obj0, obj1, out obj2);
  }

  public virtual void OnChangeLicense(
    [In] EventTimingEnum obj0,
    [In] NameValueMap obj1,
    [In] ref HandlingCodeEnum obj2)
  {
    if (this.m_OnChangeLicenseDelegate == null)
      return;
    this.m_OnChangeLicenseDelegate(obj0, obj1, out obj2);
  }

  internal PluginLicenseManagerEventsSink_SinkHelper()
  {
    this.m_dwCookie = 0;
    this.m_OnLoseLicenseDelegate = (PluginLicenseManagerEventsSink_OnLoseLicenseEventHandler) null;
    this.m_OnChangeLicenseDelegate = (PluginLicenseManagerEventsSink_OnChangeLicenseEventHandler) null;
  }
}
