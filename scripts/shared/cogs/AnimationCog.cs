using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/film.svg")]
public partial class AnimationCog : BaseCog
{
	[ExportCategory("Required Components")]
	[Export] private AnimationPlayer animationPlayer;
	
	[ExportGroup("Optional Components")]
	[Export] private Node3D[] toggleNodeVisiblity;

	public bool IsAnimationPlaying { get { return animationPlayer.IsPlaying(); } }

	[Signal] public delegate void AnimationFinishedEventHandler(string animationName);


	public override void _Ready()
	{
		if (animationPlayer != null)
		{
			animationPlayer.AnimationFinished += OnAnimationFinished;
		}
	}

	public void PlayAnimation(string animationName, bool backwards = false)
	{
		if (animationPlayer != null)
		{
			if (backwards)
			{
				animationPlayer.PlayBackwards(animationName);
			}
			else
			{
				animationPlayer.Play(animationName);
			}
		}
	}

	public void ToggleAnimationLoop(string animationName, bool loop)
	{
		if (animationPlayer != null)
		{
			Animation animation = animationPlayer.GetAnimation(animationName);
			if (animation != null)
			{
				if (loop)
				{
					animation.LoopMode = Animation.LoopModeEnum.Linear;
				}
				else
				{
					animation.LoopMode = Animation.LoopModeEnum.None;
				}
			}
		}
	}

	public void ToggleVisibleNodes(bool visible)
	{
		if (toggleNodeVisiblity != null)
		{
			foreach (Node3D node in toggleNodeVisiblity)
			{
				if (node != null)
				{
					node.Visible = visible;
				}
			}
		}
	}

	private void OnAnimationFinished(StringName animationName)
	{
		EmitSignal(SignalName.AnimationFinished, animationName);
	}
}
