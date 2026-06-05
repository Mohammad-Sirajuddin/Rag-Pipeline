// Decompiled with JetBrains decompiler
// Type: Inventor.CommandManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The CommandManager object provides functionality that interacts with the various user interaction events. See here for an overview.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[Guid("9C88D3A9-C3EB-11D3-B79E-0060B0F159EF")]
[ComImport]
public interface CommandManager
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent document of the object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Application Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50344712)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_CommandEnabled([In] CommandIDEnum BuiltInCommandId);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50344705)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StartCommand([In] CommandIDEnum BuiltInCommandId);

  [DispId(50344706)]
  CommandIDEnum _ActiveCommand { [DispId(50344706), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the active command (one that is currently running).</summary>
  [DispId(50344739)]
  string ActiveCommand { [DispId(50344739), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that causes the currently running command to be terminated.</summary>
  /// <returns />
  [DispId(50344707)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StopActiveCommand();

  [DispId(50344745)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StopAllActiveCommands();

  /// <summary>Method that causes the specified executable to be run. Using the Parameters argument you can also pass arguments to the executable.</summary>
  /// <param name="ExecutableName">
  ///     <summary>Input String that contains the full path of the executable.</summary>
  /// </param>
  /// <param name="Parameters">
  ///     <summary>Input string that contains the parameters. An empty string is valid in the case where the executable doesn't have any input arguments.</summary>
  /// </param>
  /// <returns />
  [DispId(50344708)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void StartExecutable([MarshalAs(UnmanagedType.BStr), In] string ExecutableName, [MarshalAs(UnmanagedType.BStr), In] string Parameters);

  /// <summary>Method that queries data contained by Autodesk Inventor's internal clipboard.</summary>
  /// <param name="DataType">
  ///     <summary>Indicates the type of value contained by the clipboard.</summary>
  /// </param>
  /// <param name="Data">
  ///     <summary>The actual data contained by the clipboard.</summary>
  /// </param>
  /// <returns />
  [DispId(50344737)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PeekPrivateEvent(out PrivateEventTypeEnum DataType, [MarshalAs(UnmanagedType.Struct)] out object Data);

  /// <summary>Method that posts data onto Autodesk Inventor's internal clipboard. Certain commands that usually obtain information using a dialog, i.e. Open, Save, etc., look first to see if data is on the clipboard before displaying the dialog. If valid information is on the clipboard the command will use it instead of displaying the dialog and asking the user to specify the filename.</summary>
  /// <param name="DataType">
  ///     <summary>Input constant that specifies the type of value being pushed onto Autodesk Inventor's clipboard. Most often this will be kFileNameEvent.</summary>
  /// </param>
  /// <param name="Data">
  ///     <summary>Input Variant that contains the actual data to push onto Autodesk Inventor's clipboard. When set the DateType as kBooleanEvent, then a NameValueMap object including the data name and value should be provided.</summary>
  /// </param>
  /// <returns />
  [DispId(50344711)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PostPrivateEvent([In] PrivateEventTypeEnum DataType, [MarshalAs(UnmanagedType.Struct), In] object Data);

  /// <summary>Clears the contents of Autodesk Inventor's internal clipboard.</summary>
  /// <returns />
  [DispId(50344738)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearPrivateEvents();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50344736)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _PostPrivateEvent([MarshalAs(UnmanagedType.BStr), In] string Tag, [MarshalAs(UnmanagedType.Struct), In] object Data);

  /// <summary>Method that creates and returns a new InteractionEvents object. The InteractionEvents object is created for document that is currently active.</summary>
  /// <returns />
  [DispId(50344715)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  InteractionEvents CreateInteractionEvents();

  /// <summary>Property that informs the client if Autodesk Inventor is currently in selection mode or not. This may be used, for example, by clients to test if calling the DoSelect (and related) methods will have any effect or not.</summary>
  [DispId(50344716)]
  bool SelectionActive { [DispId(50344716), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that causes Autodesk Inventor to go through the pre-selection protocol, including firing of corresponding event out the active InteractionEvents object if one is active. If a native Autodesk Inventor command is active and is in a selection mode, it gets the pre-select notification just like a native pre-selection happened. This method is useful when you want to perform picking outside of the graphic window. For example if you have a browser that has icons that represent selectable objects you can cause the selection behavior to happen as the user navigates through your browser and selects objects.</summary>
  /// <param name="Entity">
  ///     <summary>Input Autodesk Inventor object, including custom graphics object, that needs to be understood as a candidate for selection by the active selection process in progress. This entity may have been picked by a means not known to native Autodesk Inventor (say a foreign browser).</summary>
  /// </param>
  /// <returns />
  [DispId(50344717)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DoPreSelect([MarshalAs(UnmanagedType.IDispatch), In] object Entity);

  /// <summary>Method that causes Autodesk Inventor to go through the stop pre-selection protocol, including firing of corresponding event out the active InteractionEvents object if one is active. If a native Autodesk Inventor command is active and is in a selection mode, it gets the stop pre-select notification just like a native stop pre-selection happened. This method is useful when you want to perform picking outside of the graphic window. For example if you have a browser that has icons that represent selectable objects you can cause the selection behavior to happen as the user navigates through your browser and selects objects.</summary>
  /// <param name="Entity">
  ///     <summary>Input Autodesk Inventor object, including custom graphics object, that needs to be understood as a candidate for selection by the active selection process in progress. This entity may have been picked by a means not known to native Autodesk Inventor (say a foreign browser).</summary>
  /// </param>
  /// <returns />
  [DispId(50344718)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DoStopPreSelect([MarshalAs(UnmanagedType.IDispatch), In] object Entity);

  /// <summary>Method that causes Autodesk Inventor to go through the selection protocol, including firing of corresponding event out the active InteractionEvents object if one is active. If a native Autodesk Inventor command is active and is in a selection mode, it gets the select notification just like a native selection happened. This method is useful when you want to perform picking outside of the graphic window. For example if you have a browser that has icons that represent selectable objects you can cause the selection behavior to happen as the user navigates through your browser and selects objects.</summary>
  /// <param name="Entity">
  ///     <summary>Input Autodesk Inventor object, including custom graphics object, that needs to be understood as a selection by the active selection process in progress. This entity may have been picked by a means not known to native Autodesk Inventor (say a foreign browser).</summary>
  /// </param>
  /// <returns />
  [DispId(50344719)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DoSelect([MarshalAs(UnmanagedType.IDispatch), In] object Entity);

  /// <summary>Method that causes Autodesk Inventor to go through the de-selection protocol, including firing of corresponding event out the active InteractionEvents object if one is active. If a native Autodesk Inventor command is active and is in a selection mode, it gets the de-select notification just like a native de-selection happened. This method is useful when you want to perform picking outside of the graphic window. For example if you have a browser that has icons that represent selectable objects you can cause the selection behavior to happen as the user navigates through your browser and selects objects.</summary>
  /// <param name="Entity">
  ///     <summary>Input Autodesk Inventor object, including custom graphics object, that needs to be understood as being de-selected by the active selection process in progress. This entity may have been picked by a means not known to native Autodesk Inventor (say a foreign browser).</summary>
  /// </param>
  /// <returns />
  [DispId(50344720)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DoUnSelect([MarshalAs(UnmanagedType.IDispatch), In] object Entity);

  /// <summary>Property that returns the object that fires events on all user input (commands, keyboard, mouse, etc.).</summary>
  [DispId(50344710)]
  UserInputEvents UserInputEvents { [DispId(50344710), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection.</summary>
  [DispId(50344732)]
  CommandCategories CommandCategories { [DispId(50344732), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ControlDefinitions collection.</summary>
  [DispId(50344733)]
  ControlDefinitions ControlDefinitions { [DispId(50344733), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>This method allows the developer to put up prompt messages (unless the user has suppressed this prompt) much like the Visual Basic MsgBox functionality.</summary>
  /// <param name="Prompt">
  ///     <summary>The string that will appear in the dialog. The string can include "%s"  to indicate a string placeholder, while you can specify the string value using the PromptStrings argument.  The string can also specify the hyperlink with XML tags.</summary>
  /// </param>
  /// <param name="Buttons">
  ///     <summary>Describes which buttons will be used, and which is the default answer. For example "vbOKCancel + vbDefaultButton1", or "vbYesNo".</summary>
  /// </param>
  /// <param name="Title">
  ///     <summary>Each time you call the function, you can give it a new dialog title/caption. If not supplied, the title will default to "Inventor x", where x is the release number.</summary>
  /// </param>
  /// <param name="DefaultAnswer">
  ///     <summary>The default response for the dialog. (vbOK, vbYes, etc.)</summary>
  /// </param>
  /// <param name="Restrictions">
  ///                 <summary>The client can specify which of the "don't ask me" options to allow (these options are grayed on the dialog). Also, in Inventor there is an option for which window should get focus when you exit the dialog (default is the mainframe window of Inventor). Zero or more of the following, in combination (can be added together with +): General options
  /// * kNoRestrictions (Allow all of the radio button options in the dialog "Don't ask ever again", "Don't ask again this session", for all buttons)
  /// * kDontAllowNeverAgain (Disable the "Don't ever as again" option)
  /// * kDontAllowNoMoreThisSession (Disable the "Don't ask again this session" option) Button 1 options (i.e. what is allowed/not allowed if button 1 is picked)
  /// * kDontAllowButton1NeverAgain (Disable the "Don't ever ask again" option if button 1 is selected)
  /// * kDontAllowButton1NoMoreThisSession (Disable the "No more this session") Button 2 options (i.e. what is allowed/not allowed if button 2 is picked)
  /// * kDontAllowButton2NeverAgain (Disable the "Don't ever ask again" option if button 1 is selected)
  /// * kDontAllowButton2NoMoreThisSession Button 3 options (i.e. what is allowed/not allowed if button 3 is picked)
  /// * kDontAllowButton3NeverAgain (Disable the "Don't ever ask again" option if button 1 is selected)
  /// * kDontAllowButton3NoMoreThisSession </summary>
  ///             </param>
  /// <param name="PromptStrings">
  ///     <summary>Optional input String or String array or Long value. If this input is Long it can indicate the parent window handler(HWND) for this prompt. If this argument is String or String array, and the input Prompt value includes "%s" then the "%s" will be replaced by this String value or String array sequentially.</summary>
  /// </param>
  /// <returns />
  [DispId(50344740)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int PromptMessage(
    [MarshalAs(UnmanagedType.BStr), In] string Prompt,
    [In] int Buttons,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Title,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DefaultAnswer,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Restrictions,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PromptStrings);

  /// <summary>Method that allows the user to pick a single entity.</summary>
  /// <param name="Filter">
  ///     <summary>SelectionFilterEnum Entity filter</summary>
  /// </param>
  /// <param name="PromptText">
  ///     <summary>Text to display as prompt.</summary>
  /// </param>
  /// <returns />
  [DispId(50344741)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.IDispatch)]
  object Pick([In] SelectionFilterEnum Filter, [MarshalAs(UnmanagedType.BStr), In] string PromptText);

  /// <summary>Method that creates a new DragContext object.</summary>
  /// <returns />
  [DispId(50344742)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DragContext CreateDragContext();

  /// <summary>Method that creates a MiniToolbar object.</summary>
  /// <returns />
  [DispId(50344743)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MiniToolbar CreateMiniToolbar();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50344744)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int _PromptMessage([MarshalAs(UnmanagedType.BStr), In] string MessageID);
}
