namespace ComputerRepairManagement.Forms
{
    internal static class FormUtils
    {
        public static int GetNextId<T>(IEnumerable<T> items, Func<T, int> idSelector)
        {
            return items.Select(idSelector).DefaultIfEmpty(0).Max() + 1;
        }

        public static bool ConfirmDelete(IWin32Window owner, string description)
        {
            return MessageBox.Show(
                owner,
                $"Удалить {description}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static string FormatDate(DateTime? value)
        {
            return value.HasValue ? value.Value.ToString("dd.MM.yyyy HH:mm") : string.Empty;
        }

        public static string GetOrderStatusName(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.New => "Новая",
                OrderStatus.InProgress => "В работе",
                OrderStatus.Completed => "Выполнена",
                OrderStatus.Issued => "Выдана",
                OrderStatus.Cancelled => "Отменена",
                _ => status.ToString()
            };
        }

        public static string GetMovementTypeName(MovementType movementType)
        {
            return movementType switch
            {
                MovementType.Incoming => "Приход",
                MovementType.Outgoing => "Расход",
                _ => movementType.ToString()
            };
        }

        public static string GetAccessoriesName(ReceivedAccessories accessories)
        {
            if (accessories == ReceivedAccessories.None)
            {
                return "Нет";
            }

            var names = new List<string>();
            AddAccessoryName(names, accessories, ReceivedAccessories.PowerCable, "Кабель питания");
            AddAccessoryName(names, accessories, ReceivedAccessories.Charger, "Зарядное устройство");
            AddAccessoryName(names, accessories, ReceivedAccessories.Mouse, "Мышь");
            AddAccessoryName(names, accessories, ReceivedAccessories.Keyboard, "Клавиатура");
            AddAccessoryName(names, accessories, ReceivedAccessories.CarryingCase, "Чехол");
            AddAccessoryName(names, accessories, ReceivedAccessories.ExternalDrive, "Внешний диск");
            return string.Join(", ", names);
        }

        private static void AddAccessoryName(
            ICollection<string> names,
            ReceivedAccessories accessories,
            ReceivedAccessories value,
            string name)
        {
            if (accessories.HasFlag(value))
            {
                names.Add(name);
            }
        }
    }
}
