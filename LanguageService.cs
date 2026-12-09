using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace PharmacyApp;

public static class LanguageService
{
    private static readonly string[] LanguageCodes = { "tg", "ru", "en" };
    private static readonly Dictionary<string, string[]> Texts = new(StringComparer.Ordinal)
    {
        ["login.window"] = new[] { "Дорухона - Воридшавӣ", "Дорухона - Вход", "Дорухона - Sign in" },
        ["login.subtitle"] = new[] { "Системаи идоракунии дорухона", "Система управления аптекой", "Pharmacy management system" },
        ["login.title"] = new[] { "Воридшавӣ ба система", "Вход в систему", "Sign in" },
        ["login.userCode"] = new[] { "Коди шахсӣ", "Личный код", "User code" },
        ["login.codeTip"] = new[] { "Коди шахсии админ", "Личный код администратора", "Administrator user code" },
        ["login.password"] = new[] { "Парол", "Пароль", "Password" },
        ["login.passwordTip"] = new[] { "Пароли админ", "Пароль администратора", "Administrator password" },
        ["login.submit"] = new[] { "Ворид шудан", "Войти", "Sign in" },
        ["login.badCredentials"] = new[] { "Коди шахсӣ ё парол нодуруст аст.", "Неверный код или пароль.", "Incorrect user code or password." },
        ["language.label"] = new[] { "Забон", "Язык", "Language" },

        ["main.window"] = new[] { "Дорухона - Системаи идоракунии дорухона", "Дорухона - Система управления аптекой", "Дорухона - Pharmacy management system" },
        ["main.subtitle"] = new[] { "Системаи дорухона", "Аптека", "Pharmacy" },
        ["role.admin"] = new[] { "МУДИР", "АДМИНИСТРАТОР", "ADMIN" },
        ["role.cashier"] = new[] { "ФАРМАТСЕФТ", "КАССИР", "CASHIER" },
        ["role.managerName"] = new[] { "Мудири дорухона", "Администратор аптеки", "Pharmacy manager" },
        ["nav.sales"] = new[] { "🛒  Фурӯш", "🛒  Продажи", "🛒  Sales" },
        ["nav.inventory"] = new[] { "▦  Анбор", "▦  Склад", "▦  Inventory" },
        ["nav.reports"] = new[] { "▥  Ҳисобот", "▥  Отчёты", "▥  Reports" },
        ["sidebar.cashiers"] = new[] { "👤  Фарматсефтҳо", "👤  Кассиры", "👤  Cashiers" },
        ["sidebar.receiptSettings"] = new[] { "⚙  Танзими чек", "⚙  Настройки чека", "⚙  Receipt settings" },
        ["sidebar.logout"] = new[] { "←  Баромад", "←  Выйти", "←  Log out" },
        ["page.sales"] = new[] { "Фурӯши дору", "Продажа лекарств", "Medicine sales" },
        ["page.inventory"] = new[] { "Идоракунии анбор", "Управление складом", "Inventory management" },
        ["page.reports"] = new[] { "Ҳисоботи фурӯш", "Отчёт о продажах", "Sales report" },
        ["sales.searchHint"] = new[] { "Номи дору, фарматсефт ё SKU", "Название, производитель или SKU", "Medicine, manufacturer, or SKU" },
        ["sales.cartTitle"] = new[] { "Корти фурӯш", "Корзина продажи", "Sales cart" },
        ["sales.selectMedicine"] = new[] { "Дору интихоб кунед", "Выберите лекарство", "Select a medicine" },
        ["sales.details"] = new[] { "{0}  •  Нарх: {1:N2} сомонӣ  •  Анбор: {2}", "{0}  •  Цена: {1:N2} сомони  •  Остаток: {2}", "{0}  •  Price: {1:N2} somoni  •  Stock: {2}" },
        ["sales.quantity"] = new[] { "Миқдор", "Количество", "Quantity" },
        ["sales.addToCart"] = new[] { "Илова ба сабад", "Добавить в корзину", "Add to cart" },
        ["sales.cartItems"] = new[] { "Доруҳо дар сабад", "Товары в корзине", "Items in cart" },
        ["sales.removeFromCart"] = new[] { "Хориҷ аз сабад", "Убрать из корзины", "Remove from cart" },
        ["sales.total"] = new[] { "Ҷамъ", "Итого", "Total" },
        ["sales.confirm"] = new[] { "Тасдиқи фурӯш", "Подтвердить продажу", "Complete sale" },
        ["sales.selectFirst"] = new[] { "Аввал доруро аз рӯйхат интихоб кунед.", "Сначала выберите лекарство из списка.", "Select a medicine from the list first." },
        ["sales.invalidQuantity"] = new[] { "Миқдори дуруст ворид кунед.", "Введите корректное количество.", "Enter a valid quantity." },
        ["sales.emptyStock"] = new[] { "Анбор холӣ аст. Аввал миқдорро дар бахши «Анбор» ворид кунед.", "Нет в наличии. Сначала укажите остаток в разделе «Склад».", "Out of stock. Set the quantity in Inventory first." },
        ["sales.insufficientStock"] = new[] { "Дар анбор танҳо {0} адад боқӣ мондааст.", "На складе осталось только {0} шт.", "Only {0} units remain in stock." },
        ["sales.added"] = new[] { "Дору ба сабад илова шуд.", "Лекарство добавлено в корзину.", "Medicine added to cart." },
        ["sales.removeSelect"] = new[] { "Барои хориҷ кардан доруро аз сабад интихоб кунед.", "Выберите товар в корзине, чтобы убрать его.", "Select a cart item to remove it." },
        ["sales.emptyCart"] = new[] { "Аввал доруҳоро ба сабад илова кунед.", "Сначала добавьте лекарства в корзину.", "Add medicines to the cart first." },
        ["sales.cartStockChanged"] = new[] { "Миқдори «{0}» аз бақияи анбор зиёд аст.", "Количество «{0}» превышает остаток на складе.", "The quantity of “{0}” exceeds available stock." },
        ["sales.success"] = new[] { "Фурӯш бомуваффақият сабт шуд.", "Продажа успешно сохранена.", "Sale saved successfully." },

        ["inventory.add"] = new[] { "+ Доруи нав", "+ Новое лекарство", "+ New medicine" },
        ["inventory.edit"] = new[] { "Таҳрир", "Изменить", "Edit" },
        ["inventory.lowStockLimit"] = new[] { "Ҳадди ҳушдор", "Порог остатка", "Low-stock threshold" },
        ["common.sku"] = new[] { "SKU", "SKU", "SKU" },
        ["common.medicine"] = new[] { "Номи дору", "Название лекарства", "Medicine name" },
        ["common.category"] = new[] { "Категория", "Категория", "Category" },
        ["common.manufacturer"] = new[] { "Истеҳсолкунанда", "Производитель", "Manufacturer" },
        ["common.price"] = new[] { "Нарх", "Цена", "Price" },
        ["common.stock"] = new[] { "Анбор", "Остаток", "Stock" },
        ["common.time"] = new[] { "Вақт", "Время", "Time" },
        ["common.quantity"] = new[] { "Миқдор", "Количество", "Quantity" },
        ["common.total"] = new[] { "Ҷамъ", "Сумма", "Total" },
        ["common.cancel"] = new[] { "Бекор кардан", "Отмена", "Cancel" },
        ["common.save"] = new[] { "Захира кардан", "Сохранить", "Save" },
        ["common.currency"] = new[] { "сомонӣ", "сомони", "somoni" },

        ["reports.reset"] = new[] { "Сброси фурӯш ва анбор", "Сброс продаж и склада", "Reset sales and stock" },
        ["reports.resetSelect"] = new[] { "Аввал доруро аз рӯйхат интихоб кунед.", "Сначала выберите лекарство из списка.", "Select a medicine from the list first." },
        ["reports.resetTitle"] = new[] { "Сброси дорухона", "Сброс аптеки", "Reset pharmacy" },
        ["reports.resetConfirm"] = new[] { "Таърихи фурӯш пурра пок мешавад ва бақияи ҳамаи доруҳо ба 0 баробар мегардад. Каталог, кассирон ва танзимот нигоҳ дошта мешаванд. Ин амалро баргардондан мумкин нест. Идома диҳем?", "История продаж будет полностью удалена, а остатки всех лекарств станут равны 0. Каталог, кассиры и настройки сохранятся. Это действие нельзя отменить. Продолжить?", "All sales history will be deleted and every medicine stock set to 0. The catalog, cashiers, and settings will be kept. This action cannot be undone. Continue?" },
        ["reports.totalSales"] = new[] { "Фурӯши умумӣ", "Общая сумма продаж", "Total sales" },
        ["reports.salesCount"] = new[] { "Шумораи фурӯш", "Количество продаж", "Number of sales" },
        ["reports.lowStock"] = new[] { "Маҳсулоти камшуда", "Мало товара", "Low-stock products" },
        ["reports.history"] = new[] { "Таърихи фурӯш", "История продаж", "Sales history" },
        ["reports.allDates"] = new[] { "Ҳама санаҳо", "Все даты", "All dates" },
        ["reports.report"] = new[] { "📊  Ҳисобот", "📊  Отчёт", "📊  Report" },
        ["reports.today"] = new[] { "Имрӯз", "Сегодня", "Today" },
        ["reports.week"] = new[] { "Ҳафтаи охир", "Последняя неделя", "Last week" },
        ["reports.month"] = new[] { "Моҳи ҷорӣ", "Текущий месяц", "Current month" },
        ["reports.custom"] = new[] { "Аз сана то сана...", "За период...", "Custom period..." },
        ["reports.download"] = new[] { "⬇  Боргирӣ PDF", "⬇  Скачать PDF", "⬇  Download PDF" },
        ["reports.periodTitle"] = new[] { "Интихоби давраи ҳисобот", "Выбор периода отчёта", "Select report period" },
        ["reports.fromDate"] = new[] { "Аз сана", "С даты", "From date" },
        ["reports.toDate"] = new[] { "То сана", "По дату", "To date" },

        ["medicine.addTitle"] = new[] { "Илова кардани дору", "Добавить лекарство", "Add medicine" },
        ["medicine.editTitle"] = new[] { "Таҳрири дору", "Редактировать лекарство", "Edit medicine" },
        ["medicine.details"] = new[] { "Маълумоти дору", "Данные лекарства", "Medicine details" },
        ["medicine.editDetails"] = new[] { "Таҳрири маълумоти дору", "Редактирование лекарства", "Edit medicine details" },
        ["medicine.name"] = new[] { "Номи дору", "Название лекарства", "Medicine name" },
        ["medicine.manufacturer"] = new[] { "Истеҳсолкунанда", "Производитель", "Manufacturer" },
        ["medicine.priceSomoni"] = new[] { "Нарх (сомонӣ)", "Цена (сомони)", "Price (somoni)" },
        ["medicine.stockQuantity"] = new[] { "Миқдори анбор", "Количество на складе", "Stock quantity" },
        ["medicine.skuRequired"] = new[] { "SKU ва номи дору ҳатмист.", "SKU и название лекарства обязательны.", "SKU and medicine name are required." },
        ["medicine.invalidPrice"] = new[] { "Нарх дуруст ворид карда нашудааст.", "Указана неверная цена.", "Enter a valid price." },
        ["medicine.invalidQuantity"] = new[] { "Миқдори анбор дуруст ворид карда нашудааст.", "Указано неверное количество на складе.", "Enter a valid stock quantity." },
        ["medicine.invalidThreshold"] = new[] { "Ҳадди ҳушдор дуруст ворид карда нашудааст.", "Указан неверный порог остатка.", "Enter a valid low-stock threshold." },
        ["medicine.selectToEdit"] = new[] { "Аввал доруро аз рӯйхат интихоб кунед.", "Сначала выберите лекарство из списка.", "Select a medicine from the list first." },

        ["cashier.window"] = new[] { "Идоракунии фарматсефтҳо", "Управление кассирами", "Cashier management" },
        ["cashier.new"] = new[] { "Фарматсефти нав", "Новый кассир", "New cashier" },
        ["cashier.name"] = new[] { "Ном", "Имя", "Name" },
        ["cashier.loginCode"] = new[] { "Коди логин", "Код входа", "Login code" },
        ["cashier.password"] = new[] { "Парол", "Пароль", "Password" },
        ["cashier.create"] = new[] { "+ Сохтани фарматсефт", "+ Создать кассира", "+ Create cashier" },
        ["cashier.list"] = new[] { "Рӯйхати фарматсефтҳо", "Список кассиров", "Cashier list" },
        ["cashier.toggle"] = new[] { "Хомӯш / Фаъол кардан", "Отключить / Включить", "Disable / Enable" },
        ["cashier.active"] = new[] { "Фаъол", "Активен", "Active" },
        ["cashier.invalid"] = new[] { "Ном, код ва парол ҳатмист; парол бояд ҳадди ақал 4 аломат бошад.", "Имя, код и пароль обязательны; пароль должен содержать не менее 4 символов.", "Name, code, and password are required; password must be at least 4 characters." },
        ["cashier.duplicate"] = new[] { "Ин коди логин аллакай истифода шудааст.", "Этот код входа уже используется.", "This login code is already in use." },

        ["settings.window"] = new[] { "Танзими чек", "Настройки чека", "Receipt settings" },
        ["settings.title"] = new[] { "Формати шахсии чек", "Настройка чека", "Receipt setup" },
        ["settings.shopName"] = new[] { "Номи дорухона", "Название аптеки", "Pharmacy name" },
        ["settings.address"] = new[] { "Суроға", "Адрес", "Address" },
        ["settings.phone"] = new[] { "Телефон", "Телефон", "Phone" },
        ["settings.footer"] = new[] { "Матни поёни чек", "Текст внизу чека", "Receipt footer" },

        ["receipt.window"] = new[] { "Чек", "Чек", "Receipt" },
        ["receipt.sale"] = new[] { "ЧЕКИ ФУРӮШ", "ТОВАРНЫЙ ЧЕК", "SALES RECEIPT" },
        ["receipt.number"] = new[] { "Чек № {0}", "Чек № {0}", "Receipt No. {0}" },
        ["receipt.total"] = new[] { "ҲАМАГӢ", "ИТОГО", "TOTAL" },
        ["receipt.footerDefault"] = new[] { "Саломатии шумо - масъулияти мо!", "Ваше здоровье - наша забота!", "Your health is our priority!" },
        ["receipt.print"] = new[] { "Чоп кардан", "Печать", "Print" },
        ["receipt.close"] = new[] { "Бастан", "Закрыть", "Close" }
    };

    private static readonly string LanguageFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Dorugahon",
        "language.txt");
    private static int _languageIndex;

    public static string CurrentCode => LanguageCodes[_languageIndex];
    public static CultureInfo Culture => CultureInfo.GetCultureInfo(_languageIndex switch
    {
        0 => "tg-TJ",
        1 => "ru-RU",
        _ => "en-US"
    });

    public static void Load()
    {
        if (!File.Exists(LanguageFilePath))
        {
            _languageIndex = 0;
            return;
        }

        var savedCode = File.ReadAllText(LanguageFilePath).Trim();
        _languageIndex = Array.IndexOf(LanguageCodes, savedCode);
        if (_languageIndex < 0) _languageIndex = 0;
    }

    public static void Set(string code)
    {
        var index = Array.IndexOf(LanguageCodes, code);
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(code), "Unsupported language code.");

        _languageIndex = index;
        Directory.CreateDirectory(Path.GetDirectoryName(LanguageFilePath)!);
        File.WriteAllText(LanguageFilePath, code);
    }

    public static string Get(string key) =>
        Texts.TryGetValue(key, out var values) ? values[_languageIndex] : $"[{key}]";

    public static string Format(string key, params object[] arguments) =>
        string.Format(Culture, Get(key), arguments);

    public static string FormatNumber(decimal value) => value.ToString("N2", Culture);

    public static string FormatMoney(decimal value) =>
        $"{FormatNumber(value)} {Get("common.currency")}";

    public static void ApplyWindow(Window window)
    {
        ApplyElement(window);
        ApplyChildren(window);
    }

    private static void ApplyChildren(DependencyObject parent)
    {
        foreach (var child in LogicalTreeHelper.GetChildren(parent))
        {
            if (child is not DependencyObject dependencyObject) continue;
            ApplyElement(dependencyObject);
            ApplyChildren(dependencyObject);
        }
    }

    private static void ApplyElement(DependencyObject element)
    {
        if (element is not FrameworkElement frameworkElement ||
            frameworkElement.Tag is not string key ||
            !Texts.ContainsKey(key))
            return;

        switch (element)
        {
            case Window window:
                window.Title = Get(key);
                break;
            case TextBlock textBlock:
                textBlock.Text = Get(key);
                break;
            case ContentControl contentControl:
                contentControl.Content = Get(key);
                break;
        }
    }
}
