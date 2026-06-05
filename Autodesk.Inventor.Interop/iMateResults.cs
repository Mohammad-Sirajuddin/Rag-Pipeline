// Decompiled with JetBrains decompiler
// Type: Inventor.iMateResults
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

/// <summary>The iMateResults collection provides access to all of the objects in an assembly. It also supports the methods that allow the creation of iMateResult objects.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("9788ECD5-7355-4AFC-8784-B139CAC98DF3")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface iMateResults : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  iMateResult this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new iMate result. The newly created iMateResult object is returned. If the two inputs do not define a valid iMateResult the method will fail.</summary>
  /// <param name="iMateDefinition">
  ///     <summary>Input object that defines the input iMate.</summary>
  /// </param>
  /// <param name="Entity">
  ///     <summary>Input object that defines the second entity. This object must be a valid geometric entity in the assembly, such as a , WorkAxis, SketchLine, etc.</summary>
  /// </param>
  /// <param name="EntityBiasPoint">
  ///     <summary>Optional input object that is used to help in determining the initial position of the occurrence. The occurrences are repositioned in an attempt to make the bias point coincident with the iMate. This provides some general control over the position of the occurrence when it isn't being controlled by another constraint. An example of when the bias points are useful is the case when the first constraint on a part is a mate constraint. In the case where the mate is between two planes, the parts can be positioned anywhere along the infinite plane that defines their mating contact. Using the bias point you can define the position of the two occurrences, relative to each other. If a bias point is not given, one is calculated that is at the center of the parameter range of the input entity.</summary>
  /// </param>
  /// <param name="AngleEntityReversed">
  ///     <summary>Optional input Boolean that is only used when creating an angle constraint. This argument specifies if the direction of the entity should be reversed or not. A value of True indicates it should be reversed. If this argument is not provided for an angle constraint it defaults to False. This argument is ignored for all other constraint types.</summary>
  /// </param>
  /// <returns />
  [DispId(83949057)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  iMateResult AddByiMateAndEntity(
    [MarshalAs(UnmanagedType.Interface), In] iMateDefinition iMateDefinition,
    [MarshalAs(UnmanagedType.IDispatch), In] object Entity,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EntityBiasPoint,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AngleEntityReversed);

  /// <summary>Method that creates a new iMate result. The newly created iMateResult object is returned.</summary>
  /// <param name="iMateDefinitionOne">
  ///     <summary>Input object that defines the first input iMate.</summary>
  /// </param>
  /// <param name="iMateDefinitionTwo">
  ///     <summary>Input object that defines the second input iMate.</summary>
  /// </param>
  /// <returns />
  [DispId(83949058)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  iMateResult AddByTwoiMates([MarshalAs(UnmanagedType.Interface), In] iMateDefinition iMateDefinitionOne, [MarshalAs(UnmanagedType.Interface), In] iMateDefinition iMateDefinitionTwo);
}
