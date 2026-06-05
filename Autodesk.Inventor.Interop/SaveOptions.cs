// Decompiled with JetBrains decompiler
// Type: Inventor.SaveOptions
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The SaveOptions object provides access to properties that provide read and write access of the save related application options. This is somewhat equivalent to the Save tab of the Application Options dialog.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("Type")]
[Guid("A6EC8B79-931A-409E-90CE-3EE28CB9F9F4")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SaveOptions
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(50408961)]
  bool PromptSaveForRecomputableChanges { [DispId(50408961), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50408961), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether a prompt to save the document should be displayed when a document that has been migrated from a previous version of Autodesk Inventor is closed without being explicitly saved.</summary>
  [DispId(50408962)]
  bool PromptSaveForMigration { [DispId(50408962), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408962), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default save condition for a document that has been migrated from a previous version of Autodesk Inventor is closed without being explicitly saved.</summary>
  [DispId(50408967)]
  bool DefaultToSaveForMigration { [DispId(50408967), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408967), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether a prompt to save the document should be displayed when a document that has user edits.</summary>
  [DispId(50408968)]
  bool PromptSaveForUserEdits { [DispId(50408968), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408968), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default save condition for a document that has user edits.</summary>
  [DispId(50408969)]
  bool DefaultToSaveForUserEdits { [DispId(50408969), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408969), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether a prompt to save the document should be displayed when a document that has API changes.</summary>
  [DispId(50408970)]
  bool PromptSaveForAPIChanges { [DispId(50408970), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408970), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default save condition for a document that has API changes.</summary>
  [DispId(50408971)]
  bool DefaultToSaveForAPIChanges { [DispId(50408971), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408971), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether a prompt to save the document should be displayed when a document that has manual updates.</summary>
  [DispId(50408972)]
  bool PromptSaveForManualUpdates { [DispId(50408972), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408972), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default save condition for a document that has manual updates.</summary>
  [DispId(50408973)]
  bool DefaultToSaveForManualUpdates { [DispId(50408973), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408973), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether a prompt to save the document should be displayed when a document that has file resolution change.</summary>
  [DispId(50408974)]
  bool PromptSaveForFileResolutionChange { [DispId(50408974), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408974), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default save condition for a document that has file resolution change.</summary>
  [DispId(50408975)]
  bool DefaultToSaveForFileResolutionChange { [DispId(50408975), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408975), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether a prompt to save the document should be displayed when a document that has mass property update.</summary>
  [DispId(50408976)]
  bool PromptSaveForMassPropertyUpdate { [DispId(50408976), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408976), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default save condition for a document that has mass property update.</summary>
  [DispId(50408977)]
  bool DefaultToSaveForMassPropertyUpdate { [DispId(50408977), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408977), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether a prompt to save the document should be displayed when a document that has implicit update.</summary>
  [DispId(50408978)]
  bool PromptSaveForImplicitUpdate { [DispId(50408978), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408978), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default save condition for a document that has implicit update.</summary>
  [DispId(50408979)]
  bool DefaultToSaveForImplicitUpdate { [DispId(50408979), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408979), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether to save the files in library folders or not.</summary>
  [DispId(50408980)]
  bool SaveFilesInLibraryFolders { [DispId(50408980), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408980), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50408963)]
  bool ListReferencedFilesInSaveDialog { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50408963), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50408963), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the save reminder timer (in minutes).</summary>
  [DispId(50408964)]
  double SaveReminderTimer { [DispId(50408964), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408964), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether to display a save reminder to the user.</summary>
  [DispId(50408965)]
  bool ShowSaveReminder { [DispId(50408965), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408965), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether to create a tranlation report and where to save it.</summary>
  [DispId(50408966)]
  ReportLocationEnum TranslatorReportLocation { [DispId(50408966), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408966), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets whether a prompt to save the document should be displayed when a document that has model state updates.</summary>
  [DispId(50408981)]
  bool PromptSaveForModelStateUpdates { [DispId(50408981), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408981), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the default save condition for a document that has model state updates.</summary>
  [DispId(50408982)]
  bool DefaultToSaveForModelStateUpdates { [DispId(50408982), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50408982), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
