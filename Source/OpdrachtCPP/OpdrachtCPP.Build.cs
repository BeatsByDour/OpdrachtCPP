// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class OpdrachtCPP : ModuleRules
{
	public OpdrachtCPP(ReadOnlyTargetRules Target) : base(Target)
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
			"OpdrachtCPP",
			"OpdrachtCPP/Variant_Platforming",
			"OpdrachtCPP/Variant_Platforming/Animation",
			"OpdrachtCPP/Variant_Combat",
			"OpdrachtCPP/Variant_Combat/AI",
			"OpdrachtCPP/Variant_Combat/Animation",
			"OpdrachtCPP/Variant_Combat/Gameplay",
			"OpdrachtCPP/Variant_Combat/Interfaces",
			"OpdrachtCPP/Variant_Combat/UI",
			"OpdrachtCPP/Variant_SideScrolling",
			"OpdrachtCPP/Variant_SideScrolling/AI",
			"OpdrachtCPP/Variant_SideScrolling/Gameplay",
			"OpdrachtCPP/Variant_SideScrolling/Interfaces",
			"OpdrachtCPP/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
