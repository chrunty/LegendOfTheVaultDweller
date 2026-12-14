using Godot;

[GlobalClass]
public partial class HudUiController : Node
{
	[Export] private PlayerHud hud;
	[Export] private EquipmentUi equipment;
	[Export] private InventoryUi inventory;
	[Export] private InventoryUi otherInventory;
	[Export] private Label exitLabel;

	private CharacterController player;


	public override void _Ready()
	{
		EventBus.Instance.ConnectPlayerToSystems += OnConnectPlayerToSystems;
		EventBus.Instance.PlayerOpenedInventory += OnPlayerOpenedInventory;
		EventBus.Instance.PlayerOpenedContainer += OnPlayerOpenedContainer;
		EventBus.Instance.CloseUi += OnCloseUi;
	}

	private void OnConnectPlayerToSystems(CharacterController _player)
	{
		player = _player;
		hud.Init(player.GetData(), player.GetHeldItem());
	}

	private void OnPlayerOpenedInventory()
	{
		// HACK: DISABLED FOR ASSIGNMENTS
		return;

		// InventoryRig playerInventory = GetPlayerInventory();
		// if (playerInventory ==  null)
		// 	return;
		
		// HideAllPanels();

		// equipment.Display(player.GetData(), playerInventory);
		// inventory.Display(playerInventory);
		
		// otherInventory.Visible = false;
		// hud.Visible = false;

		// equipment.Visible = true;
		// inventory.Visible = true;
		// exitLabel.Visible = true;

		// UiLayerHelper.SetLayersVisibleForEquipmentUi(playerInventory.Owner, (1 << 0) | (1 << 1));
	}

	private void OnPlayerOpenedContainer(InventoryRig container)
	{
		InventoryRig playerInventory = GetPlayerInventory();
		if (playerInventory ==  null)
			return;
		
		HideAllPanels();

		equipment.Display(player.GetData(), playerInventory);
		otherInventory.Display(container);

		equipment.Visible = false;
		hud.Visible = false;

		inventory.Visible = true;
		otherInventory.Visible = true;
		exitLabel.Visible = true;
	}

	private void OnCloseUi() => HideAllPanels();

	private void HideAllPanels()
	{
		if (equipment.Visible)
			UiLayerHelper.SetLayersVisibleForEquipmentUi(GetPlayerInventory().Owner, 1 << 0);
		
		equipment.Visible = false;
		inventory.Visible = false;
		otherInventory.Visible = false;
		exitLabel.Visible = false;

		hud.Visible = true;
	}

	private InventoryRig GetPlayerInventory()
	{
		InventoryRig playerInventory = player?.GetInventory();
		if (playerInventory == null)
			GD.PushWarning("HudUiController: player has no InventoryRig. Assign one in the player's CharacterController inspector.");
		return playerInventory;
	}
}
