using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class FinishedWarehouseForm : BaseEditForm
    {
        private readonly IFinishedWarehouseRepository _warehouses;
        private readonly IStoragePlaceRepository _places;
        private readonly FinishedWarehouse? _warehouse;
        private readonly TextBox _nameTextBox = new() { Name = "nameTextBox" };
        private readonly TextBox _addressTextBox = new() { Name = "addressTextBox" };
        private readonly NumericUpDown _capacityNumeric = new()
        {
            Name = "capacityNumeric",
            Minimum = 1,
            Maximum = 1000,
            Value = 10
        };

        public FinishedWarehouseForm(
            IFinishedWarehouseRepository warehouses,
            IStoragePlaceRepository places,
            FinishedWarehouse? warehouse)
            : base(warehouse is null ? "Новый склад" : "Редактирование склада")
        {
            _warehouses = warehouses;
            _places = places;
            _warehouse = warehouse;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("Название:", _nameTextBox);
            AddField("Адрес:", _addressTextBox);
            AddField("Количество мест:", _capacityNumeric);

            if (_warehouse is not null)
            {
                _nameTextBox.Text = _warehouse.Name;
                _addressTextBox.Text = _warehouse.Address;
                _capacityNumeric.Value = _warehouse.Capacity;
            }
        }

        protected override bool SaveEntity()
        {
            var name = _nameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    this,
                    "Введите название склада.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var capacity = (int)_capacityNumeric.Value;
            var existingPlaces = _warehouse is null
                ? new List<StoragePlace>()
                : _places.GetByWarehouseId(_warehouse.Id).ToList();

            if (existingPlaces.Any(place => place.PlaceNumber > capacity))
            {
                MessageBox.Show(
                    this,
                    "Нельзя уменьшить количество мест ниже уже созданных номеров.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var id = _warehouse?.Id ?? FormUtils.GetNextId(_warehouses.GetAll(), item => item.Id);
            var warehouse = FinishedWarehouse.Create(id, name, _addressTextBox.Text, capacity);

            if (_warehouse is null)
            {
                _warehouses.Create(warehouse);
            }
            else
            {
                _warehouses.Update(warehouse);
            }

            CreateMissingPlaces(warehouse);
            return true;
        }

        private void CreateMissingPlaces(FinishedWarehouse warehouse)
        {
            var existingNumbers = _places
                .GetByWarehouseId(warehouse.Id)
                .Select(place => place.PlaceNumber)
                .ToHashSet();
            var nextId = FormUtils.GetNextId(_places.GetAll(), item => item.Id);

            for (var placeNumber = 1; placeNumber <= warehouse.Capacity; placeNumber++)
            {
                if (existingNumbers.Contains(placeNumber))
                {
                    continue;
                }

                _places.Create(StoragePlace.Create(nextId, warehouse.Id, placeNumber));
                nextId++;
            }
        }
    }
}
