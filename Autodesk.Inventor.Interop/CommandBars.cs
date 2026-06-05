// Decompiled with JetBrains decompiler
// Type: Inventor.CommandBars
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The CommandBars collection object provides access to all of the objects in Autodesk Inventor.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("6364B6D5-2994-46A5-8F53-03F63958B056")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface CommandBars : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(0)]
  CommandBar this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new CommandBar object.</summary>
  /// <param name="DisplayName">
  ///     <summary>Input string that defines the display name of the command bar. This is the name that is displayed to the user and should be localized for different locales.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Input string that defines the name of the command bar. This is the internal name and is not displayed to the user. The name must be unique with respect to all other command bars and control definitions in Inventor. The name should remain constant in all locales so it can be used to find a specific command bar.</summary>
  /// </param>
  /// <param name="CommandBarType">
  ///     <summary>Optional input that specifies the type of command bar to create. Valid inputs are kRegularCommandBar, kPopupCommandBar, kButtonPopupCommandBar, kSplitButtonCommandBar and kSplitButtonMRUCommandBar. Command bars would typically be created as regular toolbars (using the kRegularCommandBar type). If the intention is to use the command bar in a pop-up, a button pop-up, a split button control or an MRU (Most Recently Used) split button control, the type should be specified as kPopupCommandBar, kButtonPopupCommandBar, kSplitButtonCommandBar and kSplitButtonMRUCommandBar, respectively. The default value is kRegularCommandBar.</summary>
  /// </param>
  /// <param name="ClientId">
  ///     <summary>Optional input string that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}". If supplied, this string is used at Inventor start up time to determine whether the AddIn that created this command bar has since been uninstalled. If so, the command bar is deleted. Do not use this argument if programming in VBA unless you do not want the command bar to be persisted to the next session.</summary>
  /// </param>
  /// <returns />
  [DispId(50364673)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBar Add(
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [In] CommandBarTypeEnum CommandBarType = CommandBarTypeEnum.kRegularCommandBar,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ClientId);
}
