// Decompiled with JetBrains decompiler
// Type: Inventor.CommandBarPopUp
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Use F1 key to display help topic.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("32429DA6-B712-4638-8C53-B1EEE7C1D18B")]
[ComImport]
public interface CommandBarPopUp
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  CommandBar Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that specifies if the control or definition is a standard Autodesk Inventor control or definition. Built-in ones have restrictions in the edits that can be performed.</summary>
  [DispId(50365441)]
  bool BuiltIn { [DispId(50365441), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that specifies if the control has a dividing bar immediately to its left or has a dividing bar immediately above. If True, a dividing bar will be displayed. Setting this property to True for the first control in a command bar will not have any effect.</summary>
  [DispId(50365442)]
  bool GroupBegins { [DispId(50365442), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50365442), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes this command bar control.</summary>
  /// <returns />
  [DispId(50365444)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that returns the display name. This is the name that is displayed to the user. For kButtonPopupControl, kSplitButtonMRUControl and kSplitButtonControl control types, this returns the display name of the currently displayed control.</summary>
  [DispId(50365449)]
  string DisplayName { [DispId(50365449), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that gets and sets the current ControlDefinition object for kButtonPopupControl, kSplitButtonMRUControl and kSplitButtonControl control types. For other types, this property returns Nothing.</summary>
  [DispId(50365450)]
  ControlDefinition DisplayedControl { [DispId(50365450), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50365450), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the ControlDefinition object associated with this control. The ControlDefinition object is the public view of the command the ControlDefinitionHandler represents. The ControlDefinition is required as input when creating new command bar controls.</summary>
  [DispId(50365453)]
  ControlDefinition ControlDefinition { [DispId(50365453), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the object associated with this control. If the ControlType of this control is kButtonControl, kMacroControl or kComboBoxControl this property will return Nothing.</summary>
  [DispId(50365697)]
  CommandBar CommandBar { [DispId(50365697), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the style of the control. Valid types for a control are kButtonControl, kComboBoxControl, kMacroControl, kPopupControl, kButtonPopupControl, kSplitButtonMRUControl, kSplitButtonControl and kUnknownControl. An instance where kUnknownControl is returned is when an AddIn that created this control has been unloaded.</summary>
  [DispId(50365452)]
  ControlTypeEnum ControlType { [DispId(50365452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the internal unique identifier of the control. This is the name that can be used to retrieve a control from a collection.</summary>
  [DispId(50365454)]
  string InternalName { [DispId(50365454), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the index of this control within the parent command bar.</summary>
  [DispId(50365443)]
  int Index { [DispId(50365443), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Get/Put to get/set caption of popup control.</summary>
  [DispId(50365698)]
  string Caption { [DispId(50365698), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50365698), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }
}
