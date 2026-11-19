using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/tap.svg")]
public partial class InteractorCog : RayCast3D
{
	// private Array<Node3D> _interactablesInRange = [];


	// TODO: Finish building the interaction system.
	public void Interact(CharacterController characterController)
	{
		// // Clear the list of interactables in range before checking for new ones.
		// _interactablesInRange.Clear();

		// // Get all overlapping areas and check if they are InteractPoints.
		// // If they are, add them to the list of interactables in range.
		// Array<Area3D> areas = this.GetOverlappingAreas();
		// foreach (Area3D area in areas)
		// {
		// 	if (area is ActionPointCog interactPoint)
		// 		_interactablesInRange.Add(area);
		// }

		// if (_interactablesInRange.Count == 0)
		// 	return;
		
		// // Find the closest interactable and call its TryInteract method if it exists.
		// ActionPointCog closestInteractable = GetClosestInteractable();
		// closestInteractable?.TryInteract(characterController);
		IInteractable interactable;
		if (IsColliding())
		{
			interactable = GetCollider() as IInteractable;
			interactable?.TryInteract(characterController);
		}
	}

	// private ActionPointCog GetClosestInteractable()
	// {
	// 	// Find the closest interactable in range and return it or null if none are present.
	// 	ActionPointCog closestInteractable = null;
	// 	float closestDistance = float.MaxValue;

	// 	foreach (Node3D interactable in _interactablesInRange)
	// 	{
	// 		float distance = this.GlobalPosition.DistanceTo(interactable.GlobalPosition);
	// 		if (distance < closestDistance)
	// 		{
	// 			closestDistance = distance;
	// 			if (interactable is ActionPointCog interactableInterface)
	// 				closestInteractable = interactableInterface;
	// 		}
	// 	}

	// 	return closestInteractable;
	// }
}
