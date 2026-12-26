using System.Reflection;
using System.Runtime.InteropServices;

// General Information about an assembly is controlled through the following
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("ValheimArmory")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("ValheimArmory")]
[assembly: AssemblyCopyright("Copyright ©  2021")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("e3243d22-4307-4008-ba36-9f326008cde5")]

// Version information for an assembly consists of the following four values:
//
//      Major Version
//      Minor Version
//      Build Number
//      Revision
//
// You can specify all the values or you can default the Build and Revision Numbers
// by using the '*' as shown below:
// [assembly: AssemblyVersion("1.0.*")]
// Derived from the PluginVersion const so the assembly cannot disagree with
// what [BepInPlugin] reports. It was frozen at "0.0.1.0" through every release.
[assembly: AssemblyVersion(ValheimArmory.ValheimArmory.PluginVersion)]
[assembly: AssemblyFileVersion(ValheimArmory.ValheimArmory.PluginVersion)]

// Thunderstore asks AI-assisted mods to name the AI in AssemblyMetadata. This project keeps its
// assembly attributes here rather than generating them from the csproj, so csproj items would not
// reach the DLL.
[assembly: AssemblyMetadata("AI_Assisted_Creation", "This assembly was partially or fully created with the assistance of generative AI (Claude Code, using Anthropic's Claude models).")]
[assembly: AssemblyMetadata("AI_Model_Vendor", "Anthropic")]
