using Godot;

[GlobalClass]
public partial class UiLayerHelper : Node
{
	public static void SetLayersVisibleForEquipmentUi(Node node, uint mask)
	{
		if (node is VisualInstance3D n)
			n.Layers = mask;

		foreach (Node child in node.GetChildren())
			SetLayersVisibleForEquipmentUi(child, mask);
	}
}
