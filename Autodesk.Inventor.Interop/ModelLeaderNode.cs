// Decompiled with JetBrains decompiler
// Type: Inventor.ModelLeaderNode
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ModelLeaderNode represents the node in the leader of a model leader note.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("7430CE13-37A3-4A67-A645-2AAD0BB71038")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ModelLeaderNode
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the parent of the leader.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that deletes this leader node, optionally retaining any dependent nodes.</summary>
  /// <param name="RetainDependentNodes">
  ///     <summary>Input optional value that specifies if the any dependent nodes should also be deleted.  Defaults to deleting all dependent nodes.</summary>
  /// </param>
  /// <returns />
  [DispId(84024577)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete([In] bool RetainDependentNodes = false);

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Gets and sets the leader node location on the sheet.</summary>
  [DispId(84024578)]
  Point Position { [DispId(84024578), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84024578), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the attached entity of the leaf leader node.</summary>
  [DispId(84024579)]
  GeometryIntent Intent { [DispId(84024579), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84024579), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-only that returns the child nodes under this node. The count will return 0 if the node is a leaf node.</summary>
  [DispId(84024580)]
  ModelLeaderNodesEnumerator ChildNodes { [DispId(84024580), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that adds a leader branch with the input points. This is the equivalent of the 'Add Leader' command in the user interface. This method will succeed only if the HasRootNode property returns False (i.e. there are no existing leader segments). If there are existing leader segments, you should use the ModelLeaderNode.AddLeader method instead.</summary>
  /// <param name="Points">
  ///     <summary>ObjectCollection containing a series of Point objects representing a leader branch originating at the drawing annotation or symbol. The first point indicates the position of the root node. The last item in the collection can be a GeometryIntent object indicating a geometry to attach the leader branch to. The ObjectCollection must contain at least two items, else the method will fail.  The points are projected onto the orientation plane.</summary>
  /// </param>
  /// <returns />
  [DispId(84024581)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddLeader([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Points);

  /// <summary>Method that adds a leader node at the specified position between two existing leader nodes. This is the equivalent of the 'Add Vertex' command in the user interface. This method does not apply for leaf nodes.</summary>
  /// <param name="ChildNode">
  ///     <summary>LeaderNode object that specifies a child node of this node. The new node will be inserted between these two nodes. If the input node is not an immediate child, an error will occur.</summary>
  /// </param>
  /// <param name="Position">
  ///     <summary>Point object that specifies the position of the node to add. The method fails if the input position is not on the leader segment connecting the two leader nodes.  The point is projected onto the orientation plane.</summary>
  /// </param>
  /// <returns />
  [DispId(84024582)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelLeaderNode InsertNode([MarshalAs(UnmanagedType.Interface), In] ModelLeaderNode ChildNode, [MarshalAs(UnmanagedType.Interface), In] Point Position);
}
