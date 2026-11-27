using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class StoragePlaceForm : BaseEditForm
    {
        private readonly IStoragePlaceRepository _places;
        private readonly IFinishedWarehouseRepository _warehouses;
        private readonly StoragePlace? _place;
        private readonly ComboBox _warehouseComboBox = new()
        {
            Name = "warehouseComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private readonly NumericUpDown _placeNumberNumeric = new()
        {
            Name = "placeNumberNumeric",
            Minimum = 1,
            Maximum = 10000,
            Value = 1
        };

        public StoragePlaceForm(
            IStoragePlaceRepository places,
            IFinishedWarehouseRepository warehouses,
            StoragePlace? place)
            : base(place is null ? "Новое место хранения" : "Редактирование места хранения")
        {
            _places = places;
            _warehouses = warehouses;
            _place = place;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("Склад:", _warehouseComboBox);
            AddField("Номер места:", _placeNumberNumeric);

            _warehouseComboBox.DataSource = _warehouses.GetAll().ToList();
            _warehouseComboBox.DisplayMember = nameof(FinishedWarehouse.Name);
            _warehouseComboBox.ValueMember = nameof(FinishedWarehouse.Id);

            if (_place is null)
            {
                return;
            }

            _warehouseComboBox.SelectedValue = _place.WarehouseId;
            _placeNumberNumeric.Value = _place.PlaceNumber;
        }

        protected override bool SaveEntity()
        {
            if (_warehouseComboBox.SelectedItem is not FinishedWarehouse warehouse)
            {
                MessageBox.Show(
                    this,
                    "Выберите склад.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var placeNumber = (int)_placeNumberNumeric.Value;
            var warehousePlaces = _places.GetByWarehouseId(warehouse.Id).ToList();

            if (placeNumber > warehouse.Capacity)
            {
                MessageBox.Show(
                    this,
                    $"Номер места не может превышать вместимость склада ({warehouse.Capacity}).",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (warehousePlaces.Any(place => place.PlaceNumber == placeNumber && place.Id != _place?.Id))
            {
                MessageBox.Show(
                    this,
                    "На этом складе уже есть место с таким номером.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (_place is null && warehousePlaces.Count >= warehouse.Capacity)
            {
                MessageBox.Show(
                    this,
                    "На складе уже занято максимальное количество мест.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var id = _place?.Id ?? FormUtils.GetNextId(_places.GetAll(), item => item.Id);
            var place = StoragePlace.Create(id, warehouse.Id, placeNumber);

            if (_place is null)
            {
                _places.Create(place);
            }
            else
            {
                _places.Update(place);
            }

            return true;
        }
    }
}
