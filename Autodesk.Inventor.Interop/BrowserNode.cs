// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserNode
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The BrowserNode object represents a node in the browser.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("5D21C290-CB28-4861-9367-C3F1B9F0BCCB")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface BrowserNode
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent of the BrowserNode object. This may either be another BrowserNode or a BrowserPane.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns a object which defines the various inputs that were used to create the browser node.</summary>
  [DispId(50384385)]
  BrowserNodeDefinition BrowserNodeDefinition { [DispId(50384385), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a collection of the top level BrowserNode objects contained under this node.</summary>
  [DispId(50384386)]
  BrowserNodesEnumerator BrowserNodes { [DispId(50384386), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a new as a nested child of this one. The new BrowserNode is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Input object that specifies the input definition for the browser node.</summary>
  /// </param>
  /// <returns />
  [DispId(50384394)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BrowserNode AddChild([MarshalAs(UnmanagedType.Interface), In] BrowserNodeDefinition Definition);

  /// <summary>Method that ensures the BrowserNode object is visible.</summary>
  /// <returns />
  [DispId(50384387)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EnsureVisible();

  /// <summary>Specifies the BrowserNode object is expanded.</summary>
  [DispId(50384388)]
  bool Expanded { [DispId(50384388), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50384388), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>This method will simulate a mouse hover on the browser node.</summary>
  /// <returns />
  [DispId(50384390)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DoPreSelect();

  /// <summary>This method will simulate a mouse click on the browser node.</summary>
  /// <returns />
  [DispId(50384391)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DoSelect();

  /// <summary>Property that returns whether the object is selected or not.</summary>
  [DispId(50384392)]
  bool Selected { [DispId(50384392), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether the browser node is visible or not.</summary>
  [DispId(50384393)]
  bool Visible { [DispId(50384393), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50384393), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the fully qualified label of the BrowserNode.</summary>
  [DispId(50384389)]
  string FullPath { [DispId(50384389), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that deletes the browser node. All of its child browser nodes are deleted as well. None of the corresponding browser node definitions nor the client node resources are deleted, however. This method will fail for built-in browser nodes.</summary>
  /// <returns />
  [DispId(50384395)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that returns all browser nodes referencing the specified BrowserNodeDefinition below this BrowserNode. For instance, in the case of a shared sketch, two browser nodes reference the same definition.</summary>
  /// <param name="Definition">
  ///     <summary>Input BrowserNodeDefinition object to get the referenced nodes for.</summary>
  /// </param>
  /// <returns />
  [DispId(50384396)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BrowserNodesEnumerator AllReferencedNodes([MarshalAs(UnmanagedType.Interface), In] BrowserNodeDefinition Definition);

  [DispId(50384397)]
  bool OverrideNativeGraying { [DispId(50384397), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50384397), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(50384398)]
  object NativeObject { [DispId(50384398), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns a collection of all browser folders contained directly under this node in the browser.</summary>
  [DispId(50384399)]
  BrowserFoldersEnumerator BrowserFolders { [DispId(50384399), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a new BrowserNode at the specified location. The new BrowserNode is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Input object that defines the input definition for the browser node.</summary>
  /// </param>
  /// <param name="TargetNode">
  ///     <summary>Input BrowserNode object that specifies the node adjacent to which the new node should be inserted.</summary>
  /// </param>
  /// <param name="InsertBefore">
  ///     <summary>Input Boolean that specifies whether the new node should be inserted before or after the target node.</summary>
  /// </param>
  /// <returns />
  [DispId(50384400)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BrowserNode InsertChild(
    [MarshalAs(UnmanagedType.Interface), In] BrowserNodeDefinition Definition,
    [MarshalAs(UnmanagedType.Interface), In] BrowserNode TargetNode,
    [In] bool InsertBefore);
}
