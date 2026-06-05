// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarControls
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

/// <summary>The MiniToolbarControls object contains the controls within a minitoolbar and methods to create new controls.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("79093216-BF48-46A2-9BFA-2D15CCB8BADD")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface MiniToolbarControls : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  MiniToolbarControl this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new button control within the MiniToolbar.</summary>
  /// <param name="InternalName">
  ///     <summary>Input String that specifies an internal name for the control.</summary>
  /// </param>
  /// <param name="DisplayName">
  ///     <summary>Input String that specifies a display name for the control.  If this is specified to be a null string, the control does not display any text.</summary>
  /// </param>
  /// <param name="ToolTipText">
  ///     <summary>Input String that specifies the tooltip text for the control.</summary>
  /// </param>
  /// <param name="StandardIcon">
  ///     <summary>Optional input IPictureDisp that specifies the icon to use for the control.  A standard size icon is 16 pixels wide and 16 pixels high.</summary>
  /// </param>
  /// <param name="LargeIcon">
  ///     <summary>Optional input IPictureDisp that specifies the icon to use for the control.  A standard size icon is 24 pixels wide and 24 pixels high.</summary>
  /// </param>
  /// <returns />
  [DispId(50444801)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarButton AddButton(
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StandardIcon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LargeIcon);

  /// <summary>Method that creates a new check box control within the MiniToolbar.</summary>
  /// <param name="InternalName">
  ///     <summary>Input String that specifies an internal name for the control.</summary>
  /// </param>
  /// <param name="DisplayName">
  ///     <summary>Input String that specifies a display name for the control.  If this is specified to be a null string, the control does not display any text.</summary>
  /// </param>
  /// <param name="ToolTipText">
  ///     <summary>Input String that specifies the tooltip text for the control.</summary>
  /// </param>
  /// <param name="Checked">
  ///     <summary>Input Boolean that specifies whether to initially display the control as checked.</summary>
  /// </param>
  /// <param name="StandardIcon">
  ///     <summary>Optional input IPictureDisp that specifies the icon to use for the control.  A standard size icon is 16 pixels wide and 16 pixels high.</summary>
  /// </param>
  /// <param name="LargeIcon">
  ///     <summary>Optional input IPictureDisp that specifies the large icon to use for the control.  A large size icon is 24 pixels wide and 24 pixels high.</summary>
  /// </param>
  /// <returns />
  [DispId(50444802)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarCheckBox AddCheckBox(
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText,
    [In] bool Checked,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StandardIcon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LargeIcon);

  /// <summary>Method that creates a new dropdown control within the MiniToolbar.</summary>
  /// <param name="InternalName">
  ///     <summary>Input String that specifies an internal name for the control.</summary>
  /// </param>
  /// <param name="ShowIcon">
  ///     <summary>Optional input Boolean that specifies whether the icon associated with the currently selected item should be displayed on the face of the control.</summary>
  /// </param>
  /// <param name="ShowText">
  ///     <summary>Optional input Boolean that specifies whether the display name associated with the currently selected item should be displayed on the face of the control.</summary>
  /// </param>
  /// <param name="HasMRUBehavior">
  ///     <summary>Specifies if this button displays the most recently selected item from the list.  When True, the item displayed on the button is the item last selected from the list.  If False, the text of the button is independent of the list.</summary>
  /// </param>
  /// <param name="IsSplitButton">
  ///     <summary>Optional input Boolean that specifies whether this is a split button dropdown control.  If set to True, a separator is added between the currently selected item and the dropdown arrow within the control, and the currently selected item is clickable by the user.</summary>
  /// </param>
  /// <returns />
  [DispId(50444804)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarDropdown AddDropdown(
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [In] bool ShowIcon = true,
    [In] bool ShowText = false,
    [In] bool HasMRUBehavior = true,
    [In] bool IsSplitButton = false);

  /// <summary>Method that creates a new combobox control within the MiniToolbar.</summary>
  /// <param name="InternalName">
  ///     <summary>Input String that specifies an internal name for the control.</summary>
  /// </param>
  /// <param name="ShowIcon">
  ///     <summary>Optional input Boolean that specifies whether the icon associated with the currently selected item should be displayed on the face of the control.</summary>
  /// </param>
  /// <param name="ShowText">
  ///     <summary>Optional input Boolean that specifies whether the text associated with the currently selected item should be displayed on the face of the control.</summary>
  /// </param>
  /// <param name="Width">
  ///                 <summary>Optional input Boolean that specifies whether the text associated with the currently selected item should be displayed on the face of the control.
  /// Note: The width and height of the dropdown area of the control are automatically calculated based on the contents.</summary>
  ///             </param>
  /// <returns />
  [DispId(50444803)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarComboBox AddComboBox([MarshalAs(UnmanagedType.BStr), In] string InternalName, [In] bool ShowIcon = false, [In] bool ShowText = true, [In] int Width = 0);

  /// <summary>Method that creates a new label control within the MiniToolbar.</summary>
  /// <param name="InternalName">
  ///     <summary>Input String that specifies an internal name for the control.</summary>
  /// </param>
  /// <param name="Text">
  ///     <summary>Input String that specifies a display name for the control.  If this is specified to be a null string, the control does not display any text.</summary>
  /// </param>
  /// <param name="ToolTipText">
  ///     <summary>Input String that specifies the tooltip text for the control.</summary>
  /// </param>
  /// <param name="StandardIcon">
  ///     <summary>Optional input IPictureDisp that specifies the icon to use for the control.  A standard size icon is 16 pixels wide and 16 pixels high.</summary>
  /// </param>
  /// <param name="LargeIcon">
  ///     <summary>Optional input IPictureDisp that specifies the large icon to use for the control.  A large size icon is 24 pixels wide and 24 pixels high.</summary>
  /// </param>
  /// <returns />
  [DispId(50444805)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarControl AddLabel(
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.BStr), In] string Text,
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StandardIcon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LargeIcon);

  /// <summary>Method that creates a new line within the MiniToolbar.</summary>
  /// <returns />
  [DispId(50444806)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarControl AddNewLine();

  /// <summary>Method that creates a new separator within the MiniToolbar.</summary>
  /// <returns />
  [DispId(50444807)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarControl AddSeparator();

  /// <summary>Method that creates a new value edit control within the MiniToolbar.</summary>
  /// <param name="InternalName">
  ///     <summary>Input String that specifies an internal name for the control.</summary>
  /// </param>
  /// <param name="ToolTipText">
  ///     <summary>Input String that specifies the tooltip text for the control.</summary>
  /// </param>
  /// <param name="UnitsType">
  ///     <summary>Input enum that specifies the units type for the value editor.</summary>
  /// </param>
  /// <param name="Expression">
  ///     <summary>Input String that specifies the initial value to display in the value editor.</summary>
  /// </param>
  /// <param name="DisplayName">
  ///     <summary>Input String that specifies the label text to display next to the value field.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Optional input Long that specifies the width of the value editor in pixels. If not specified (or specified to be 0), an internal default width value is used.</summary>
  /// </param>
  /// <param name="StandardIcon">
  ///     <summary>Optional input IPictureDisp that specifies the icon to use for the control.  A standard size icon is 16 pixels wide and 16 pixels high.</summary>
  /// </param>
  /// <param name="LargeIcon">
  ///     <summary>Optional input IPictureDisp that specifies the large icon to use for the control.  A large size icon is 24 pixels wide and 24 pixels high.</summary>
  /// </param>
  /// <returns />
  [DispId(50444808)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarValueEditor AddValueEditor(
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText,
    [In] ValueUnitsTypeEnum UnitsType,
    [MarshalAs(UnmanagedType.BStr), In] string Expression,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName = "",
    [In] int Width = 0,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StandardIcon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LargeIcon);

  /// <summary>Method that creates a new slider control within the MiniToolbar.</summary>
  /// <param name="InternalName">
  ///     <summary>Input String that specifies an internal name for the control.</summary>
  /// </param>
  /// <param name="DisplayName">
  ///     <summary>Input String that specifies a display name for the control.  If this is specified to be a null string, the control does not display any text.</summary>
  /// </param>
  /// <param name="ToolTipText">
  ///     <summary>Input String that specifies the tooltip text for the control.</summary>
  /// </param>
  /// <param name="ValueType">
  ///     <summary>Input enum that specifies if the slider will handle integer or decimal numbers.  Valid values are kDoubleType or kIntegerType.</summary>
  /// </param>
  /// <param name="Maximum">
  ///     <summary>Input Double that specifies the maximum value of the slider.  If the ValueType argument is kIntegerType then this value will be rounded to the nearest integer.</summary>
  /// </param>
  /// <param name="Minimum">
  ///     <summary>Input Double that specifies the minimum value of the slider.  If the ValueType argument is kIntegerType then this value will be rounded to the nearest integer.</summary>
  /// </param>
  /// <param name="NumberOfTicks">
  ///     <summary>Input Long that sets the number of tick marks displayed.  This does not include the start and end marks.</summary>
  /// </param>
  /// <param name="StepsBetweenTicks">
  ///     <summary>Input Long that sets the number of steps the slider will move to go from one tick to the next.  This controls the resolution and the corresponding values that can be returned by the slider.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Long that sets the width of the slider in pixels.</summary>
  /// </param>
  /// <returns />
  [DispId(50444809)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarSlider AddSlider(
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText,
    [In] ValueTypeEnum ValueType,
    [In] double Maximum,
    [In] double Minimum,
    [In] int NumberOfTicks,
    [In] int StepsBetweenTicks,
    [In] int Width);

  [DispId(50444810)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarTextEditor AddTextEditor(
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText,
    [MarshalAs(UnmanagedType.BStr), In] string TextValue,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName = "",
    [In] int Width = 0,
    [In] int Height = 0,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StandardIcon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LargeIcon);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50444811)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbarTextBox AddTextBox(
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.BStr), In] string TextValue,
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName = "",
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText = "");
}
