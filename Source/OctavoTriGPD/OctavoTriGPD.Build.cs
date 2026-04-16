// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class OctavoTriGPD : ModuleRules
{
	public OctavoTriGPD(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"OctavoTriGPD",
			"OctavoTriGPD/Variant_Platforming",
			"OctavoTriGPD/Variant_Platforming/Animation",
			"OctavoTriGPD/Variant_Combat",
			"OctavoTriGPD/Variant_Combat/AI",
			"OctavoTriGPD/Variant_Combat/Animation",
			"OctavoTriGPD/Variant_Combat/Gameplay",
			"OctavoTriGPD/Variant_Combat/Interfaces",
			"OctavoTriGPD/Variant_Combat/UI",
			"OctavoTriGPD/Variant_SideScrolling",
			"OctavoTriGPD/Variant_SideScrolling/AI",
			"OctavoTriGPD/Variant_SideScrolling/Gameplay",
			"OctavoTriGPD/Variant_SideScrolling/Interfaces",
			"OctavoTriGPD/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
