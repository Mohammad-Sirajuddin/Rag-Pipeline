// Decompiled with JetBrains decompiler
// Type: Inventor.TranslatorAddInServer
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object required to be supported by Server to qualify as an Autodesk Inventor Translator AddIn.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("6ECCBC7F-A50D-11D4-8DE4-0010B541CAA8")]
[ComImport]
public interface TranslatorAddInServer
{
  /// <summary>Invoked by Autodesk Inventor after creating the AddIn. AddIn should initialize within this call.</summary>
  /// <param name="AddInSiteObject">
  ///     <summary>Input argument that specifies the object, which provides access to the Autodesk Inventor Application object.</summary>
  /// </param>
  /// <param name="FirstTime">
  ///     <summary>The FirstTime flag, if True, indicates to the Addin that this is the first time it is being loaded and to take some specific action. It does not take these actions when this flag is False. Typically, when the flag is True, the AddIn proceeds to create all of the objects under the UserInterfaceManager that it needs - Environments, Ribbons and Controls. These objects are persistent, but if this is the first time the Addin is loaded, they need to be created from scratch. When the FirstTime flag is False, meaning the Addin has already been loaded, it only needs to create the objects under the CommandManager - CommandCategories and ControlDefinitions.</summary>
  /// </param>
  /// <returns />
  [DispId(50336257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate([MarshalAs(UnmanagedType.Interface), In] ApplicationAddInSite AddInSiteObject, [In] bool FirstTime);

  /// <summary>Invoked by Autodesk Inventor to shut down the AddIn. AddIn should complete shutdown within this call.</summary>
  /// <returns />
  [DispId(50336258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Deactivate();

  /// <summary>Invoked by Autodesk Inventor in response to user requesting the execution of an AddIn-supplied command. AddIn must perform the command within this call.</summary>
  /// <param name="CommandID">
  ///     <summary>Input Long that specifies the command to execute.</summary>
  /// </param>
  /// <returns />
  [DispId(50336259)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExecuteCommand(int CommandID);

  /// <summary>Gets the IUnknown of the object implemented inside the AddIn that supports AddIn-specific API.</summary>
  [DispId(50336260)]
  object Automation { [DispId(50336260), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(50343681)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_HasOpenOptions(
    [MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap DefaultOptions);

  /// <summary>Show the open options for the specified data-source. This method is only called if True was returned from HasOpenOptions.</summary>
  /// <param name="SourceData">
  ///     <summary>Input DataMedium object that specifies the data source.</summary>
  /// </param>
  /// <param name="Context">
  ///     <summary>Input TranslationContext object that can be used to determine the context for the translation.</summary>
  /// </param>
  /// <param name="ChosenOptions">
  ///     <summary>Input NameValueMap that specifies the options chosen.</summary>
  /// </param>
  /// <returns />
  [DispId(50343682)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowOpenOptions(
    [MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap ChosenOptions);

  /// <summary>Open the data specified by the data-source.</summary>
  /// <param name="SourceData">
  ///     <summary>Input DataMedium object that specifies the data source.</summary>
  /// </param>
  /// <param name="Context">
  ///     <summary>Input TranslationContext object that can be used to determine the context for the translation.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Input NameValueMap that specifies translation options.</summary>
  /// </param>
  /// <param name="TargetObject">
  ///     <summary>Input/output object in which to place the data from the data source.</summary>
  /// </param>
  /// <returns />
  [DispId(50343683)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Open(
    [MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    [MarshalAs(UnmanagedType.IDispatch), In, Out] ref object TargetObject);

  [DispId(50343684)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_HasSaveCopyAsOptions(
    [MarshalAs(UnmanagedType.IDispatch), In] object SourceObject,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap DefaultOptions);

  /// <summary>Show the save options for the specified data-source. This method is only called if True was returned from HasSaveCopyAsOptions.</summary>
  /// <param name="SourceObject">
  ///     <summary>Input object that specifies the source of the data to show the save options for.</summary>
  /// </param>
  /// <param name="Context">
  ///     <summary>Input TranslationContext object that can be used to determine the context for the translation.</summary>
  /// </param>
  /// <param name="ChosenOptions">
  ///     <summary>Input NameValueMap that specifies the options chosen.</summary>
  /// </param>
  /// <returns />
  [DispId(50343685)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowSaveCopyAsOptions(
    [MarshalAs(UnmanagedType.IDispatch), In] object SourceObject,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap ChosenOptions);

  /// <summary>Save the specified document to the specified data-source.</summary>
  /// <param name="SourceObject">
  ///     <summary>Input object that specifies the source of the data to be saved.</summary>
  /// </param>
  /// <param name="Context">
  ///     <summary>Input TranslationContext object that can be used to determine the context for the translation.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Input NameValueMap that specifies translation options.</summary>
  /// </param>
  /// <param name="TargetData">
  ///     <summary>Input DataMedium object that specifies the medium of the data to be saved.</summary>
  /// </param>
  /// <returns />
  [DispId(50343686)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveCopyAs(
    [MarshalAs(UnmanagedType.IDispatch), In] object SourceObject,
    [MarshalAs(UnmanagedType.Interface), In] TranslationContext Context,
    [MarshalAs(UnmanagedType.Interface), In] NameValueMap Options,
    [MarshalAs(UnmanagedType.Interface), In] DataMedium TargetData);

  /// <summary>Obtains the thumbnail, if any, for the given data-source. Could be a metafile handle (long) or the interface to a StdPicture object.</summary>
  /// <param name="SourceData">
  ///     <summary>Input DataMedium object that specifies the data source.</summary>
  /// </param>
  /// <returns />
  [DispId(50343687)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Struct)]
  object GetThumbnail([MarshalAs(UnmanagedType.Interface), In] DataMedium SourceData);
}
