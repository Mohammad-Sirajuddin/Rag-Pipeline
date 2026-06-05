// Decompiled with JetBrains decompiler
// Type: Inventor.ControlDefinitions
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

/// <summary>The ControlDefinitions collection object provides access to existing objects.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("B9D982C4-3FFF-4796-AD6D-C6D1F16D7BA9")]
[ComImport]
public interface ControlDefinitions : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(0)]
  ControlDefinition this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that adds a newButtonDefinition object.</summary>
  /// <param name="DisplayName">
  ///     <summary>Input String that specifies the display name associated with this definition. The display name is the text that is displayed to the user. Because this string is displayed to the user, you should consider localizing it for different languages.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Input String value that defines the unique name of the definition. This name is never displayed to the user. The name must be unique with respect to all other control definitions and command bars in Inventor. Because of the uniqueness requirement, it is recommended that you add your application name to the name to help eliminate naming conflicts. For example instead of the name "Analyze" it might be "ACMEAnalyze".</summary>
  /// </param>
  /// <param name="Classification">
  ///     <summary>Input that sets the classification for this ControlDefinition. These classifications are bits and can be combined to designate that a command falls within more than one classification.</summary>
  /// </param>
  /// <param name="ClientId">
  ///     <summary>Optional input string that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}".</summary>
  /// </param>
  /// <param name="DescriptionText">
  ///     <summary>Optional input String that specifies the description text for this definition. The description text is displayed in the status bar when the mouse is moved over a control associated with the definition. If not supplied the display name will be used for the description text.</summary>
  /// </param>
  /// <param name="ToolTipText">
  ///     <summary>Optional input String that specifies the tool tip text for this definition. If not supplied the display name will be used for the tool tip text.</summary>
  /// </param>
  /// <param name="StandardIcon">
  ///     <summary>Optional input Picture (IPictureDisp) object that specifies the standard size icon to use for the controls using this definition. A standard size icon is 16 pixels wide and 16 pixels high. If not supplied the button will be created as a text only button and the LargeIcon argument is ignored.</summary>
  /// </param>
  /// <param name="LargeIcon">
  ///     <summary>Optional input Picture (IPictureDisp) object that specifies the large size icon to use for the controls using this definition. A large size icon is 32 wide by 32 high. If not supplied and a standard size icon is supplied a large icon will be automatically created by scaling the standard size icon. Because scaling a bitmap does not necessarily create a good image, it is recommended that you create and supply a large bitmap.</summary>
  /// </param>
  /// <param name="ButtonDisplay">
  ///     <summary>constant indicating whether to display text and icons on a button. The default value is kDisplayTextInLearningMode.</summary>
  /// </param>
  /// <returns />
  [DispId(50371330)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ButtonDefinition AddButtonDefinition(
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [In] CommandTypesEnum Classification,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ClientId,
    [MarshalAs(UnmanagedType.BStr), In] string DescriptionText = "",
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StandardIcon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LargeIcon,
    [In] ButtonDisplayEnum ButtonDisplay = ButtonDisplayEnum.kDisplayTextInLearningMode);

  /// <summary>Method that creates a new ComboBoxDefinition object.</summary>
  /// <param name="DisplayName">
  ///     <summary>Input String that specifies the display name associated with this definition. The display name is the text that is displayed to the user. Because this string is displayed to the user, you should consider localizing it for different languages.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Input String value that defines the unique name of the definition. This name is never displayed to the user. The name must be unique with respect to all other control definitions and command bars in Inventor. Because of the uniqueness requirement, it is recommended that you add your application name to the name to help eliminate naming conflicts. For example instead of the name 'Analyze' it might be 'ACMEAnalyze'.</summary>
  /// </param>
  /// <param name="Classification">
  ///     <summary>Input that sets the classification for this ControlDefinition. These classifications are bits and can be combined to designate that a command falls within more than one classification.</summary>
  /// </param>
  /// <param name="DropDownWidth">
  ///     <summary>Input Long that specifies the width (in pixels) of the drop-down portion of a combo box.</summary>
  /// </param>
  /// <param name="ClientId">
  ///     <summary>Optional input string that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}".</summary>
  /// </param>
  /// <param name="DescriptionText">
  ///     <summary>Optional input String that specifies the description text for this definition. The description text is displayed in the status bar when the mouse is moved over a control associated with the definition. If not supplied the display name will be used for the description text.</summary>
  /// </param>
  /// <param name="ToolTipText">
  ///     <summary>Optional input String that specifies the tool tip text for this definition. If not supplied the display name will be used for the tool tip text.</summary>
  /// </param>
  /// <param name="StandardIcon">
  ///     <summary>Optional input Picture (IPictureDisp) object that specifies the standard size icon to use for the controls using this definition. A standard size icon is 16 pixels wide and 16 pixels high. All icons use 16 colors. If not supplied the button will be created as a text only button and the LargeIcon argument is ignored.</summary>
  /// </param>
  /// <param name="LargeIcon">
  ///     <summary>Optional input Picture (IPictureDisp) object that specifies the large size icon to use for the controls using this definition. A large size icon is 24 pixels wide and 24 pixels high. All icons use 16 colors. If not supplied and a standard size icon is supplied a large icon will be automatically created by scaling the standard size icon. Because scaling a bitmap does not necessarily create a good image, it is recommended that you create and supply a large bitmap.</summary>
  /// </param>
  /// <param name="ButtonDisplay">
  ///     <summary>constant indicating whether to display text and icons on a button.</summary>
  /// </param>
  /// <returns />
  [DispId(50371331)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ComboBoxDefinition AddComboBoxDefinition(
    [MarshalAs(UnmanagedType.BStr), In] string DisplayName,
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [In] CommandTypesEnum Classification,
    [In] int DropDownWidth,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ClientId,
    [MarshalAs(UnmanagedType.BStr), In] string DescriptionText = "",
    [MarshalAs(UnmanagedType.BStr), In] string ToolTipText = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StandardIcon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LargeIcon,
    [In] ButtonDisplayEnum ButtonDisplay = ButtonDisplayEnum.kDisplayTextInLearningMode);

  /// <summary>Method that creates a new MacroControlDefinition object. The MacroControlDefinition object is used to define the information associated with a button that can be used to execute an Inventor VBA macro, insert an iPart, insert an iFeature or execute an EXE.</summary>
  /// <param name="MacroOrProgram">
  ///     <summary>Input String that defines the VBA macro to run, the external file to insert or EXE program to run. A VBA macro must be a Public Sub defined in a standard code module of the Application VBA project. The Sub cannot have any input arguments. The Sub is specified using 'Module.SubName' format. For example the Sub MovePart in a module named AsmTools would be specified by 'AsmTools.MovePart'. If a filename with a .ipt extension is supplied it is assumed to be an iPart. The filename must be a full filename. If an external EXE is specified, this argument must be the full path to the EXE.</summary>
  /// </param>
  /// <returns />
  [DispId(50371329)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MacroControlDefinition AddMacroControlDefinition([MarshalAs(UnmanagedType.BStr), In] string MacroOrProgram);

  /// <summary>Gets/Sets whether the multi-character Command Aliases delivered with Inventor should be used.&amp;nbsp;The equivalent UI option is found under the 'Keyboard' tab of the Customize dialog.</summary>
  [DispId(50371332)]
  bool UseDefaultMultiCharAliases { [DispId(50371332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50371332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
