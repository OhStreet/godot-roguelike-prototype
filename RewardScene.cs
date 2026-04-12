using Godot;
using System;

public partial class RewardScene : Node2D
{
	private RewardOption[] rewardOptions;
	private Label card1NameLabel;
	private Label card1DescriptionLabel;
	private Button card1ChooseButton;

	private Label card2NameLabel;
	private Label card2DescriptionLabel;
	private Button card2ChooseButton;

	private Label card3NameLabel;
	private Label card3DescriptionLabel;
	private Button card3ChooseButton;

	public override void _Ready()
	{
		card1NameLabel = GetNode<Label>("UI/RootUI/MainMargin/MainVBox/RewardRow/RewardCard1/CardVBox/NameLabel");
		card1DescriptionLabel = GetNode<Label>("UI/RootUI/MainMargin/MainVBox/RewardRow/RewardCard1/CardVBox/DescriptionLabel");
		card1ChooseButton = GetNode<Button>("UI/RootUI/MainMargin/MainVBox/RewardRow/RewardCard1/CardVBox/ChooseButton");

		card2NameLabel = GetNode<Label>("UI/RootUI/MainMargin/MainVBox/RewardRow/RewardCard2/CardVBox/NameLabel");
		card2DescriptionLabel = GetNode<Label>("UI/RootUI/MainMargin/MainVBox/RewardRow/RewardCard2/CardVBox/DescriptionLabel");
		card2ChooseButton = GetNode<Button>("UI/RootUI/MainMargin/MainVBox/RewardRow/RewardCard2/CardVBox/ChooseButton");

		card3NameLabel = GetNode<Label>("UI/RootUI/MainMargin/MainVBox/RewardRow/RewardCard3/CardVBox/NameLabel");
		card3DescriptionLabel = GetNode<Label>("UI/RootUI/MainMargin/MainVBox/RewardRow/RewardCard3/CardVBox/DescriptionLabel");
		card3ChooseButton = GetNode<Button>("UI/RootUI/MainMargin/MainVBox/RewardRow/RewardCard3/CardVBox/ChooseButton");

		rewardOptions = RewardPools.BuildRewardOptions(GetRunState());

		card1NameLabel.Text = rewardOptions[0].Name;
		card1DescriptionLabel.Text = rewardOptions[0].Description;

		card2NameLabel.Text = rewardOptions[1].Name;
		card2DescriptionLabel.Text = rewardOptions[1].Description;

		card3NameLabel.Text = rewardOptions[2].Name;
		card3DescriptionLabel.Text = rewardOptions[2].Description;

		card1ChooseButton.Pressed += () => OnRewardChosen(0);
		card2ChooseButton.Pressed += () => OnRewardChosen(1);
		card3ChooseButton.Pressed += () => OnRewardChosen(2);
	}

	private void OnRewardChosen(int index)
	{
		var runState = GetRunState();
		rewardOptions[index].ApplyEffect(runState);
		LoadNextLevel();
	}

	private RunState GetRunState()
	{
		return GetNode<RunState>("/root/RunState");
	}
	private void LoadNextLevel()
	{
		var runState = GetRunState();

		if (string.IsNullOrEmpty(runState.PendingNextLevelPath))
		{
			GD.PrintErr("PendingNextLevelPath is empty.");
			return;
		}

		GetTree().ChangeSceneToFile(runState.PendingNextLevelPath);
	}
}
