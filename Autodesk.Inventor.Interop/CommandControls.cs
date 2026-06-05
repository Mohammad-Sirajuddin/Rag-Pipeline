// Decompiled with JetBrains decompiler
// Type: Inventor.CommandControls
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

/// <summary>The CommandControls collection object provides access to a collection of user interface controls and provides methods to create additional controls.</summary>
[Guid("DE07F599-C9C0-4843-8EFE-D5083EBEFB1D")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface CommandControls : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(0)]
  CommandControl this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new button CommandControl object. An example of this type of control is the 'Extrude' feature command button.</summary>
  /// <param name="ButtonDefinition">
  ///     <summary>Input ButtonDefinition object that specifies the object to associate with this control.</summary>
  /// </param>
  /// <param name="UseLargeIcon">
  ///     <summary>Optional input Boolean that specifies whether to use large icon or small icon for the control. If not specified, the small icon is used by default.</summary>
  /// </param>
  /// <param name="ShowText">
  ///     <summary>Optional input Boolean that specifies whether to display text (display name) for the control. If not specified, text is displayed by default.</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425601)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddButton(
    [MarshalAs(UnmanagedType.Interface), In] ButtonDefinition ButtonDefinition,
    [In] bool UseLargeIcon = false,
    [In] bool ShowText = true,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a new popup CommandControl object. An example of this type of control is the 'Display Mode' drop down (Shaded, Hidden Edge, Wireframe) available on the 'View' tab of the ribbon in parts and assemblies.</summary>
  /// <param name="ButtonDefinitions">
  ///     <summary>Input ObjectCollection containing the ButtonDefinition objects hosted by this control. The first ButtonDefinition is used as the displayed control. Also, the internal and display names of the first definition are used for the control. The internal name of the control remains unchanged regardless of the currently displayed control.</summary>
  /// </param>
  /// <param name="UseLargeIcon">
  ///     <summary>Optional input Boolean that specifies whether to use large icon or small icon for the control. If not specified, the small icon is used by default.</summary>
  /// </param>
  /// <param name="ShowText">
  ///     <summary>Optional input Boolean that specifies whether to display text (display name) for the control. If not specified, text is displayed by default.</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425602)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddButtonPopup(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ButtonDefinitions,
    [In] bool UseLargeIcon = false,
    [In] bool ShowText = true,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a new combo-box CommandControl object.</summary>
  /// <param name="ComboBoxDefinition">
  ///     <summary>Input ComboBoxDefinition object that specifies the object to associate with this control.</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425603)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddComboBox(
    [MarshalAs(UnmanagedType.Interface), In] ComboBoxDefinition ComboBoxDefinition,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a new macro CommandControl object.</summary>
  /// <param name="MacroControlDefinition">
  ///     <summary>Input MacroControlDefinition object that specifies the object to associate with this control.</summary>
  /// </param>
  /// <param name="UseLargeIcon">
  ///     <summary>Optional input Boolean that specifies whether to use large icon or small icon for the control. If not specified, the small icon is used by default.</summary>
  /// </param>
  /// <param name="ShowText">
  ///     <summary>Optional input Boolean that specifies whether to display text (display name) for the control. If not specified, text is displayed by default.</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425604)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddMacro(
    [MarshalAs(UnmanagedType.Interface), In] MacroControlDefinition MacroControlDefinition,
    [In] bool UseLargeIcon = false,
    [In] bool ShowText = true,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a new popup CommandControl object. An example of this type of control is the 'Switch' control available in the Windows panel of the View tab.</summary>
  /// <param name="DisplayedControl">
  ///     <summary>Input ButtonDefinition object that specifies the displayed control for the control. This ButtonDefinition is only used to extract the icons and the display name for the control.</summary>
  /// </param>
  /// <param name="ButtonDefinitions">
  ///     <summary>Input ObjectCollection containing the ButtonDefinition objects hosted by this control.</summary>
  /// </param>
  /// <param name="UseLargeIcon">
  ///     <summary>Optional input Boolean that specifies whether to use large icon or small icon for the control. If not specified, the small icon is used by default.</summary>
  /// </param>
  /// <param name="ShowText">
  ///     <summary>Optional input Boolean that specifies whether to display text (display name) for the control. If not specified, text is displayed by default.</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425605)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddPopup(
    [MarshalAs(UnmanagedType.Interface), In] ButtonDefinition DisplayedControl,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ButtonDefinitions,
    [In] bool UseLargeIcon = false,
    [In] bool ShowText = true,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a new separator CommandControl object.</summary>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425606)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddSeparator([MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "", [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a new split button CommandControl object. An example of this type of control is the 'New File' split button drop down available in the Quick Access Toolbar.</summary>
  /// <param name="DisplayedControl">
  ///     <summary>Input ButtonDefinition object that specifies the default control for the control. This is the control that is always displayed to the user.</summary>
  /// </param>
  /// <param name="ButtonDefinitions">
  ///     <summary>Input ObjectCollection containing the ButtonDefinition objects hosted by this control. This collection may include the displayed control, but doesn't have to.</summary>
  /// </param>
  /// <param name="UseLargeIcon">
  ///     <summary>Optional input Boolean that specifies whether to use large icon or small icon for the control. If not specified, the small icon is used by default.</summary>
  /// </param>
  /// <param name="ShowText">
  ///     <summary>Optional input Boolean that specifies whether to display text (display name) for the control. If not specified, text is displayed by default.</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425607)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddSplitButton(
    [MarshalAs(UnmanagedType.Interface), In] ButtonDefinition DisplayedControl,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ButtonDefinitions,
    [In] bool UseLargeIcon = false,
    [In] bool ShowText = true,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a new split button MRU (Most Recently Used) CommandControl object. An example of this type of control is the 'Circle' drop down in the Sketch tab of the ribbon.</summary>
  /// <param name="ButtonDefinitions">
  ///     <summary>Input ObjectCollection containing the ButtonDefinition objects hosted by this control. The first ButtonDefinition is used as the displayed control. Also, the internal and display names of the first definition are used for the control. The internal name of the control remains unchanged regardless of the currently displayed control.</summary>
  /// </param>
  /// <param name="UseLargeIcon">
  ///     <summary>Optional input Boolean that specifies whether to use large icon or small icon for the control. If not specified, the small icon is used by default.</summary>
  /// </param>
  /// <param name="ShowText">
  ///     <summary>Optional input Boolean that specifies whether to display text (display name) for the control. If not specified, text is displayed by default.</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425608)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddSplitButtonMRU(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ButtonDefinitions,
    [In] bool UseLargeIcon = false,
    [In] bool ShowText = true,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a new gallery CommandControl object. An example of this type of control is the gallery control available in the Symbols panel of the Annotate tab in drawings.</summary>
  /// <param name="ButtonDefinitions">
  ///     <summary>Input ObjectCollection containing the ButtonDefinition objects hosted by this control. The internal and display names of the first definition are used for the control.</summary>
  /// </param>
  /// <param name="DisplayAsComboBox">
  ///     <summary>Optional input Boolean that specifies whether to display the controls as a window (see Symbols panel in Annotate tab of drawings) or a combobox (see Insert panel of Manage tab in parts).  If not specified, a default of False is assumed and the control is displayed as a window.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Optional input Long that specifies the width for the control.  If not specified, a default value of 200 is used.</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425609)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddGallery(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ButtonDefinitions,
    [In] bool DisplayAsComboBox = false,
    [In] int Width = 200,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a new toggle popup CommandControl object. An example of this type of control is the 'Object Visibility' control available in the Visibility panel of the Views tab.</summary>
  /// <param name="DisplayedControl">
  ///     <summary>Input ButtonDefinition object that specifies the displayed control for the control. This ButtonDefinition is only used to extract the icons and the display name for the control.</summary>
  /// </param>
  /// <param name="ButtonDefinitions">
  ///     <summary>Input ObjectCollection containing the ButtonDefinition objects hosted by this control. Use the ButtonDefinition.Pressed property to query whether the toggle is checked or unchecked.</summary>
  /// </param>
  /// <param name="UseLargeIcon">
  ///     <summary>Optional input Boolean that specifies whether to use large icon or small icon for the control. If not specified, the small icon is used by default.</summary>
  /// </param>
  /// <param name="ShowText">
  ///     <summary>Optional input Boolean that specifies whether to display text (display name) for the control. If not specified, text is displayed by default.</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425610)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddTogglePopup(
    [MarshalAs(UnmanagedType.Interface), In] ButtonDefinition DisplayedControl,
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ButtonDefinitions,
    [In] bool UseLargeIcon = false,
    [In] bool ShowText = true,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);

  /// <summary>Method that creates a copy of an existing CommandControl object as a child control of the current CommandControl. This can be used to copy controls between ribbon panels.</summary>
  /// <param name="CommandControl">
  ///     <summary>CommandControl to copy</summary>
  /// </param>
  /// <param name="TargetControlInternalName">
  ///     <summary>Optional input String that specifies the internal name of an existing control to position the new control next to. If specified, the InsertBeforeTargetControl argument indicates whether to place the new control before or after the target control. If not specified, the new control is positioned at the end.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetControl">
  ///     <summary>Optional input Boolean that specifies whether to position the new control before or after the target control. The argument defaults to False and is not used if the TargetControlInternalName argument is not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(50425611)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandControl AddCopy(
    [MarshalAs(UnmanagedType.Interface), In] CommandControl CommandControl,
    [MarshalAs(UnmanagedType.BStr), In] string TargetControlInternalName = "",
    [In] bool InsertBeforeTargetControl = false);
}
