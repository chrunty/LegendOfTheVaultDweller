using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/chest.svg")]
public partial class InventoryRig : BaseRig
{
	[ExportCategory("Required Inventory Assembly Components")]
	[Export] public InventoryData DefaultData { get; private set; }
	public Inventory Contents { get; private set; }

	public string InventoryName = "Container";
	public bool IsOpen { get; private set; } = false;


	public override void _Ready()
	{
		base._Ready();

		Contents = new Inventory(DefaultData);
	}

	public override void _EnterTree()
	{
		base._EnterTree();

		EventBus.Instance.PlayerOpenedContainer += OnPlayerOpenedContainer;
		EventBus.Instance.PlayerOpenedInventory += OnOtherUiShown;
		EventBus.Instance.PlayerClosedUi += OnOtherUiShown;
	}

	public override void _ExitTree()
	{
		base._ExitTree();

		EventBus.Instance.PlayerOpenedContainer -= OnPlayerOpenedContainer;
		EventBus.Instance.PlayerOpenedInventory -= OnOtherUiShown;
		EventBus.Instance.PlayerClosedUi -= OnOtherUiShown;
	}

	public void Init(string name = "")
	{
		if (name != "")
			InventoryName = name;
	}

	public void OpenInventory()
	{
		
		EventBus.Instance.EmitSignal(EventBus.SignalName.PlayerOpenedContainer, this);
	}
	
	public void CloseInventory()
	{
		EventBus.Instance.EmitSignal(EventBus.SignalName.PlayerClosedUi);

		IsOpen = false;
	}

	private void OnPlayerOpenedContainer(InventoryRig container) => IsOpen = container == this;
	private void OnOtherUiShown() => IsOpen = false;
}
