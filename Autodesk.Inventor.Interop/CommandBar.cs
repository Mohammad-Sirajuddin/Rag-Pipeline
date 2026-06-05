// Decompiled with JetBrains decompiler
// Type: Inventor.CommandBar
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The CommandBar object represents an individual command bar. See the article in the overviews section.</summary>
[Guid("EF0F253F-6AF9-40A8-BD13-B136E00B6588")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface CommandBar
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent of the CommandBar.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Application Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns whether the command bar is built-in or not. True if it is a standard Autodesk Inventor command bar. A built-in command bar has restrictions on the modifications that can be performed. For example, a built-in command bar cannot be deleted.</summary>
  [DispId(50364929)]
  bool BuiltIn { [DispId(50364929), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the collection. This collection provides access to the controls on the command bar.</summary>
  [DispId(50364930)]
  CommandBarControls Controls { [DispId(50364930), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property returning the type of the command bar. The possible return values are kRegularCommandBar, kPopupCommandBar, kButtonPopupCommandBar, kSplitButtonCommandBar and kSplitButtonMRUCommandBar.</summary>
  [DispId(50364933)]
  CommandBarTypeEnum CommandBarType { [DispId(50364933), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a by making a copy of this command bar. New command bar controls are created for the copied command bar, but the underlying definitions for the control are the same.</summary>
  /// <param name="DisplayName">
  ///     <summary>Input string that defines the display name of the copied command bar. This is the name that is displayed to the user and should be localized for different locales.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Input string that defines the name of the copied command bar. This is the internal name and is not displayed to the user. The name must be unique with respect to all other command bars and control definitions in Inventor. The name should remain constant in all locales so it can be used to find a specific command bar.</summary>
  /// </param>
  /// <param name="ClientId">
  ///     <summary>Optional input string that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}'. If supplied, this string is used at Inventor start up time to determine whether the AddIn that created this command bar has since been uninstalled. If so, the command bar is deleted. Do not use this argument if programming in VBA unless you do not want the command bar to be persisted to the next session.</summary>
  /// </param>
  /// <returns />
  [DispId(50364934)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBar Copy([MarshalAs(UnmanagedType.BStr), In] string DisplayName, [MarshalAs(UnmanagedType.BStr), In] string InternalName, [MarshalAs(UnmanagedType.BStr), In] string ClientId = "");

  /// <summary>Method that deletes this CommandBar object.</summary>
  /// <returns />
  [DispId(50364931)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that returns the display name. This is the name that is displayed to the user.</summary>
  [DispId(50364932)]
  string DisplayName { [DispId(50364932), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50364932), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the name. The name is the internal unique identifier for the CommandBar.</summary>
  [DispId(50364935)]
  string InternalName { [DispId(50364935), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that specifies if this command bar is visible or not. Setting this property will fail if the CommandBarType is not kRegularCommandBar.</summary>
  [DispId(50364939)]
  bool Visible { [DispId(50364939), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50364939), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the string that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}".</summary>
  [DispId(50364936)]
  string ClientId { [DispId(50364936), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
