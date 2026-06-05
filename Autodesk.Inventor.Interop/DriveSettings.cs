// Decompiled with JetBrains decompiler
// Type: Inventor.DriveSettings
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DriveSettings object provides access to various drive relationship related settings for assembly constraints and joints.</summary>
[CoClass(typeof (DriveSettingsClass))]
[Guid("F8FEB6D6-1D1A-4472-9429-1FF06A76DB9E")]
[ComImport]
public interface DriveSettings : DriveSettingsObject, DriveSettingsSink_Event
{
}
