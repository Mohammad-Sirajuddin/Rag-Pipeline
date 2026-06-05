// Decompiled with JetBrains decompiler
// Type: Inventor.DesignProjectManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DesignProjectManager object provides access to project files related functionality in Inventor.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("4A60CB5E-1EE8-4180-A801-194704F3021E")]
[DefaultMember("Type")]
[ComImport]
public interface DesignProjectManager
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the DesignProjects collection object containing all the projects.</summary>
  [DispId(50401025)]
  DesignProjects DesignProjects { [DispId(50401025), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the currently active design project. Use DesignProject.Activate method to activate a project.</summary>
  [DispId(50401026)]
  DesignProject ActiveDesignProject { [DispId(50401026), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parent Application or ApprenticeServerComponent object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that returns whether the given file is located within the active project using the resolution rules of the project, and additionally returns the path type (library, workspace, workgroup) and its name.</summary>
  /// <param name="FileName">
  ///     <summary>Input String that specifies the name of a file.  This can either be a full file name (recommended), a relative file name or a file name with no path.</summary>
  /// </param>
  /// <param name="ProjectPathType">
  ///     <summary>Output LocationTypeEnum that returns where the input file was found. Possible returns values are: kLibraryLocation, kWorkspaceLocation, kWorkgroupLocation, kUnknownLocation (if none of the above or if the file is not found within the project).</summary>
  /// </param>
  /// <param name="ProjectPathName">
  ///     <summary>Output String that returns the name of the library, workspace or workgroup that the file was found in. Returns a null string if none of the above.</summary>
  /// </param>
  /// <returns />
  [DispId(50401027)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsFileInActiveProject(
    [MarshalAs(UnmanagedType.BStr), In] string FileName,
    out LocationTypeEnum ProjectPathType,
    [MarshalAs(UnmanagedType.BStr)] out string ProjectPathName);

  /// <summary>Method that runs the file resolver from the source path and attempts to find the destination file name, in the active project. The full file name of the resolved file is returned. A null string is returned if no file was resolved to.</summary>
  /// <param name="SourcePath">
  ///     <summary>Input String that specifies the source path to start the file resolution from.</summary>
  /// </param>
  /// <param name="DestinationFileName">
  ///     <summary>Input String that specifies the destination file name to resolve to. This can either be a relative file name or a full file name.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Optional input Variant reserved for future use. Currently ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(50401028)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string ResolveFile([MarshalAs(UnmanagedType.BStr), In] string SourcePath, [MarshalAs(UnmanagedType.BStr), In] string DestinationFileName, [MarshalAs(UnmanagedType.Struct), Optional] object Options);

  /// <summary>Method that adds an options button to the Projects dialog. The returned button object can be used to receive an OnClick event fired when the user clicks the option button.</summary>
  /// <param name="ClientId">
  ///     <summary>Input string that uniquely identifies the client.</summary>
  /// </param>
  /// <param name="DisplayName">
  ///     <summary>Input string that specifies the dispaly name of the control.</summary>
  /// </param>
  /// <param name="ToolTipText">
  ///     <summary>Input string that specifies the tooltip text.</summary>
  /// </param>
  /// <param name="StandardIcon">
  ///     <summary>Optional input Picture (IPictureDisp) object that specifies the icon to use for the control.</summary>
  /// </param>
  /// <returns />
  [DispId(50401029)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ProjectOptionsButton AddOptionsButton(
    [MarshalAs(UnmanagedType.BStr), In] string ClientId,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StandardIcon);
}
