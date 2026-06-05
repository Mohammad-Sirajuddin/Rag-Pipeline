// Decompiled with JetBrains decompiler
// Type: Inventor.CommandBarControls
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

/// <summary>The CommandBarControls collection object provides access to all of the source objects in Autodesk Inventor, along with the ability to add new CommandBarControl objects. The command bars represent all of the menus and toolbars.</summary>
[Guid("67B1BC45-4518-4DB9-A5D3-C0364374BB80")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface CommandBarControls : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(0)]
  CommandBarControl this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of CommandBarControls in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50365185)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarControl _Add([In] BarControlTypeEnum Type, [MarshalAs(UnmanagedType.Struct), In, Optional] object Command, [MarshalAs(UnmanagedType.Struct), In, Optional] object Before, [MarshalAs(UnmanagedType.Struct), In, Optional] object Temporary);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50365186)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarControl Add([In] BarControlTypeEnum Type, [MarshalAs(UnmanagedType.Struct), In, Optional] object ControlDefinition, [MarshalAs(UnmanagedType.Struct), In, Optional] object Before);

  /// <summary>Method that creates a new button CommandBarControl object.</summary>
  /// <param name="ButtonDefinition">
  ///     <summary>Input ButtonDefinition object that specifies the object to associate with this control.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>Optional input Long that defines the position of the new control on the command bar. The new control will be inserted before the control at this position. If this argument is omitted, the control is added at the end of the specified command bar.</summary>
  /// </param>
  /// <returns />
  [DispId(50365187)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarControl AddButton([MarshalAs(UnmanagedType.Interface), In] ButtonDefinition ButtonDefinition, [In] int Before = 0);

  /// <summary>Method that creates a new macro CommandBarControl object.</summary>
  /// <param name="MacroControlDefinition">
  ///     <summary>Input MacroControlDefinition object that specifies the object to associate with this control.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>Optional input Long that defines the position of the new control on the command bar. The new control will be inserted before the control at this position. If this argument is omitted, the control is added at the end of the specified command bar.</summary>
  /// </param>
  /// <returns />
  [DispId(50365192)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarControl AddMacro([MarshalAs(UnmanagedType.Interface), In] MacroControlDefinition MacroControlDefinition, [In] int Before = 0);

  /// <summary>Method that creates a new combo-box CommandBarControl object.</summary>
  /// <param name="ComboBoxDefinition">
  ///     <summary>Input ComboBoxDefinition object that specifies the object to associate with this control.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>Optional input Long that defines the position of the new control on the command bar. The new control will be inserted before the control at this position. If this argument is omitted, the control is added at the end of the specified command bar.</summary>
  /// </param>
  /// <returns />
  [DispId(50365188)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarControl AddComboBox([MarshalAs(UnmanagedType.Interface), In] ComboBoxDefinition ComboBoxDefinition, [In] int Before = 0);

  /// <summary>Method that creates a new popup CommandBarControl object. An example of this type of control is the 'Display Mode' drop down (Shaded, Hidden Edge, Wireframe) available on the standard toolbar in part and assembly environments.</summary>
  /// <param name="CommandBar">
  ///     <summary>Input CommandBar object that specifies the CommandBar to associate with this control. The CommandBarType of the command bar must be kButtonPopupCommandBar, else an error will occur.</summary>
  /// </param>
  /// <param name="DisplayedControl">
  ///     <summary>Optional Input ControlDefinition object that specifies the default control for the control. This is the control that shows on the top of the control when the control is first displayed. If not specified, the first ControlDefinition on the input command bar is used.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>Optional input Long that defines the position of the new control on the command bar. The new control will be inserted before the control at this position. If this argument is omitted, the control is added at the end of the specified command bar.</summary>
  /// </param>
  /// <returns />
  [DispId(50365189)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarControl AddButtonPopup([MarshalAs(UnmanagedType.Interface), In] CommandBar CommandBar, [MarshalAs(UnmanagedType.Struct), In, Optional] object DisplayedControl, [In] int Before = 0);

  /// <summary>Method that creates a new split button CommandBarControl object. An example of this type of control is the 'New File' split button drop down available on all standard toolbars.</summary>
  /// <param name="CommandBar">
  ///     <summary>Input CommandBar object that specifies the CommandBar to associate with this control. The CommandBarType of the command bar must be kSplitButtonCommandBar, else an error will occur.</summary>
  /// </param>
  /// <param name="DisplayedControl">
  ///     <summary>Optional Input ControlDefinition object that specifies the default control for the control. This is the control that shows on the top of the control when the control is first displayed. This ControlDefinition must be present in the input CommandBar. If not specified, the first ControlDefinition on the input command bar is used.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>Optional input Long that defines the position of the new control on the command bar. The new control will be inserted before the control at this position. If this argument is omitted, the control is added at the end of the specified command bar.</summary>
  /// </param>
  /// <returns />
  [DispId(50365190)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarControl AddSplitButton([MarshalAs(UnmanagedType.Interface), In] CommandBar CommandBar, [MarshalAs(UnmanagedType.Struct), In, Optional] object DisplayedControl, [In] int Before = 0);

  /// <summary>Method that creates a new split button MRU (Most Recently Used) CommandBarControl object. An example of this type of control is the 'Sketch Constraints' drop down in the Sketch toolbar/panel bar.</summary>
  /// <param name="CommandBar">
  ///     <summary>Input CommandBar object that specifies the CommandBar to associate with this control. The CommandBarType of the command bar must be kSplitButtonMRUCommandBar, else an error will occur.</summary>
  /// </param>
  /// <param name="DisplayedControl">
  ///     <summary>Optional Input ControlDefinition object that specifies the default control for the control. This is the control that shows on the top of the control when the control is first displayed. This ControlDefinition must be present in the input CommandBar. If not specified, the first ControlDefinition on the input command bar is used.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>Optional input Long that defines the position of the new control on the command bar. The new control will be inserted before the control at this position. If this argument is omitted, the control is added at the end of the specified command bar.</summary>
  /// </param>
  /// <returns />
  [DispId(50365191)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarControl AddSplitButtonMRU([MarshalAs(UnmanagedType.Interface), In] CommandBar CommandBar, [MarshalAs(UnmanagedType.Struct), In, Optional] object DisplayedControl, [In] int Before = 0);

  /// <summary>Method that creates a new popup CommandBarControl object. An example of this type of control is the 'Help' control on the menu bar.</summary>
  /// <param name="CommandBar">
  ///     <summary>Input CommandBar object that specifies the CommandBar to associate with this control. The CommandBarType of the command bar must be kPopupCommandBar, else an error will occur.</summary>
  /// </param>
  /// <param name="Before">
  ///     <summary>Optional input Long that defines the position of the new control on the command bar. The new control will be inserted before the control at this position. If this argument is omitted, the control is added at the end of the specified command bar.</summary>
  /// </param>
  /// <returns />
  [DispId(50365193)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  CommandBarControl AddPopup([MarshalAs(UnmanagedType.Interface), In] CommandBar CommandBar, [In] int Before = 0);
}
