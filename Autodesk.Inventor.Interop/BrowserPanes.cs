// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserPanes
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

/// <summary>The BrowserPanes object provides access to the existing objects of the browser and allows you to create additional panes. See the article in the overviews section.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("1EBEC999-3A4D-4A4C-A35A-3F2E773DD56D")]
[ComImport]
public interface BrowserPanes : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of browser panes in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  BrowserPane this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Property that returns the that is currently being displayed.</summary>
  [DispId(50362882)]
  BrowserPane ActivePane { [DispId(50362882), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates and returns a new BrowserPane object. The BrowserPane created is one that is explicitly used to house ActiveX controls.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies the name of the BrowserPane object. This is the name that will be displayed to the user. The name must be unique with respect to the other browser panes currently created for the document. It can be changed programmatically at any time, and can be localized. It can also be used as an index into the BrowserPanes collection.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Input string that identifies the ActiveX control that will be displayed on the pane. This identifier can be either the ProgID or the GUID of the control as a string, (including the braces "{ }"). This string will also be used to uniquely identify the BrowserPane within the collection. This identifier string once provided cannot be changed.</summary>
  /// </param>
  /// <returns />
  [DispId(50362881)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BrowserPane Add([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string InternalName);

  /// <summary>Method that creates and returns a new BrowserPane object. The BrowserPane created is one in which Inventor's BrowserTreeNodes can be instanced to generate a completely customizable tree view.</summary>
  /// <param name="Name">
  ///     <summary>Input string that specifies the name of the browser pane. This is the name that will be displayed to the user. The name must be unique with respect to the other browser panes currently created for the document. It can be changed programmatically at any time, and can be localized. It can also be used as an index into the BrowserPanes collection.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Input string that uniquely identifies the application. Suggestions are to use the 'ProgID' of the Add-In creating the pane or its CLSID in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}", although any unique string is valid. If the Add-In is going to create more than one such pane, you would want to further qualify the string by appending a suffix to the CLSID, say "{}:0" and "{}:1", etc.</summary>
  /// </param>
  /// <param name="TopNodeDefinition">
  ///     <summary>Input definition object that will be used to build the single topmost node that starts the browser tree.</summary>
  /// </param>
  /// <returns />
  [DispId(50362883)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BrowserPane AddTreeBrowserPane(
    [MarshalAs(UnmanagedType.BStr), In] string Name,
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.Interface), In] BrowserNodeDefinition TopNodeDefinition);

  /// <summary>Property that returns the collection of ClientNodeResource objects. A ClientNodeResource holds the icons necessary to define the open, closed and status images for all of the ClientBrowserNodes associated with this document. The ClientNodeResources collection has a method that allows you to add a new set of images that can then be used to create a new ClientBrowserNodeDefinition.</summary>
  [DispId(50362884)]
  ClientNodeResources ClientNodeResources { [DispId(50362884), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a new The definition object can then be further used to construct ClientBrowserNodes that make up the tree in a custom tree-browser pane. The new ClientBrowserNodeDefinition is returned. Note that this node definition object is constructed and has an identity within the 'name space' or context of the entire owning document.</summary>
  /// <param name="Label">
  ///     <summary>Input string that specifies the label of the browser node. This label will be displayed as the text of this resulting browser node.</summary>
  /// </param>
  /// <param name="Id">
  ///     <summary>Input long that uniquely identifies the Client Browser Node Definition within the scope of this Document.</summary>
  /// </param>
  /// <param name="Icon">
  ///     <summary>ClientNodeResource that specifies the bitmap pictures for the node.</summary>
  /// </param>
  /// <param name="ToolTipText">
  ///     <summary>Optional input string that specifies the tool tip to be displayed for the node.</summary>
  /// </param>
  /// <param name="ExpandedIcon">
  ///     <summary>Optional input of a 16X16 pixel image. If this argument is not supplied then the StandardIcon is used for the purpose when the corresponding BrowserNode is to be displayed in an expanded state.</summary>
  /// </param>
  /// <param name="DisplayState">
  ///     <summary>Optional input BrowserNodeDisplayStateEnum that specifies the display state to use for the node.</summary>
  /// </param>
  /// <param name="StateIconToolTipText">
  ///     <summary>Optional input string that specifies the tool tip to be displayed for the state icon.</summary>
  /// </param>
  /// <returns />
  [DispId(50362885)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ClientBrowserNodeDefinition CreateBrowserNodeDefinition(
    [MarshalAs(UnmanagedType.BStr), In] string Label,
    [In] int Id,
    [MarshalAs(UnmanagedType.Interface), In] ClientNodeResource Icon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ToolTipText,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ExpandedIcon,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DisplayState,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object StateIconToolTipText);

  /// <summary>Property that returns the events sink object for the BrowserPanes object.</summary>
  [DispId(50362886)]
  BrowserPanesEvents BrowserPanesEvents { [DispId(50362886), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50362887)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BrowserPane AddTransientTreeBrowserPane(
    [MarshalAs(UnmanagedType.BStr), In] string Name,
    [MarshalAs(UnmanagedType.BStr), In] string InternalName,
    [MarshalAs(UnmanagedType.Interface), In] BrowserNodeDefinition TopNodeDefinition);

  /// <summary>Method to obtain the NativeBrowserNodeDefinition object corresponding to a data model object.Also see CreateNativeBrowserNodeDefinition for information on creating a new client browser node definition.</summary>
  /// <param name="NativeObject">
  ///     <summary>The object for whom to obtain the NativeBrowserNodeDefinition.</summary>
  /// </param>
  /// <returns />
  [DispId(50362888)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  NativeBrowserNodeDefinition GetNativeBrowserNodeDefinition([MarshalAs(UnmanagedType.IDispatch), In] object NativeObject);

  /// <summary>Method that returns the specified ClientBrowserNodeDefinition.</summary>
  /// <param name="ClientId">
  ///     <summary>Input string that specifies ClientId associated with the definition.</summary>
  /// </param>
  /// <param name="Id">
  ///     <summary>Input long that uniquely identifies the Client Browser Node Definition within the scope of this Document.</summary>
  /// </param>
  /// <returns />
  [DispId(50362889)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ClientBrowserNodeDefinition GetClientBrowserNodeDefinition([MarshalAs(UnmanagedType.BStr), In] string ClientId, [In] int Id);

  /// <summary>Method that creates and returns a new BrowserPane object. The BrowserPane created is one that is explicitly used to house un-registered ActiveX Controls.</summary>
  /// <param name="Name">
  ///     <summary>Input string that specifies the name of the browser pane.  This is the name that will be displayed to the user.  And thus is expected to be localized. The name must be unique with respect to the other browser panes currently created for the document. It can be changed, programmatically, at any time. It may also be used to index into the BrowserPanes collection.</summary>
  /// </param>
  /// <param name="InternalName">
  ///     <summary>Input string that uniquely identifies the application. Suggestions are to use the 'ProgID' of the Add-In creating the pane or its CLSID in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}", although any unique string is valid. If the Add-In is going to create more than one such pane, you would want to further qualify the string by appending a suffix to the CLSID, say "{}:0" and "{}:1", etc.</summary>
  /// </param>
  /// <param name="ManifestFileName">
  ///                 <summary>Input the full filename of the manifest which defines the information of an un-registered ActiveX control.
  /// Sample manifest can be like below:
  /// &lt;?xml version="1.0" encoding="UTF-8" standalone="yes"?&gt;
  /// &lt;assembly xmlns="urn:schemas-microsoft-com:asm.v1" manifestVersion="1.0"&gt;
  /// &lt;file name = "x64\SimpleMFCControl.ocx"&gt;
  /// &lt;typelib tlbid="{E230D8E9-C189-49AA-A932-01B5F43507EB}" version="1.0" helpdir=""/&gt;
  /// &lt;comClass progid = "SIMPLEMFCCONTROL.SIMPLEMFCCONTROLCtrl.1" clsid="{50CCD357-FA53-42B6-8B06-C5D6AB37CDBF}" threadingModel = "Apartment"/&gt;
  /// &lt;/file&gt;
  /// &lt;comInterfaceExternalProxyStub name="_DSIMPLEMFCCONTROLEvents" iid="{B1A2EFBE-A44E-4A40-A4CA-801685A6A624}" tlbid="{E230D8E9-C189-49AA-A932-01B5F43507EB}" proxyStubClsid32="{00020420-0000-0000-C000-000000000046}"/&gt;
  /// &lt;comInterfaceExternalProxyStub name="_DSIMPLEMFCCONTROL" iid="{EA9F39CD-0356-4F7C-8DA8-DE913DB64D99}" tlbid="{E230D8E9-C189-49AA-A932-01B5F43507EB}" proxyStubClsid32="{00020420-0000-0000-C000-000000000046}"/&gt;
  /// &lt;/assembly&gt; </summary>
  ///             </param>
  /// <returns />
  [DispId(50362890)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BrowserPane AddByManifest([MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.BStr), In] string InternalName, [MarshalAs(UnmanagedType.BStr), In] string ManifestFileName);

  /// <summary>Method that returns the NativeBrowserNodeDefinition that corresponds to the input object.</summary>
  /// <param name="NativeObject">
  ///     <summary>Input object to return the definition for.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Optinoal input NameValueMap object to specify options for how to find the definition. Below are the valid values:
  /// Name = DepthFirst, Value = Boolean that indicates whether the search is depth first. If this is set to Ture then it will search the browser nodes recursively in depth level, otherwise it will search the top browser nodes first and then their children. If this is not specified it defaults to True.</summary>
  ///             </param>
  /// <returns />
  [DispId(50362891)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  NativeBrowserNodeDefinition GetNativeBrowserNodeDefinitionWithOptions(
    [MarshalAs(UnmanagedType.IDispatch), In] object NativeObject,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);
}
