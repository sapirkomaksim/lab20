using System;

namespace Lab20_SRP_OOP
{
    // 1. МОДЕЛЬ ДАНИХ
    // [ООП: Інкапсуляція]
    // Ми об'єднуємо дані (Id, Name, Amount) в один об'єкт Order.
    // Це дозволяє передавати всі дані разом, а не окремими змінними.
    public class Order
    {
        // Властивості (Properties) приховують внутрішні поля і дають доступ до даних
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public double TotalAmount { get; set; }
        public string Status { get; set; }

        public Order(int id, string customerName, double totalAmount)
        {
            Id = id;
            CustomerName = customerName;
            TotalAmount = totalAmount;
            Status = "New";
        }
    }

    // 2. АБСТРАКЦІЇ (ІНТЕРФЕЙСИ)
    // [ООП: Абстракція]
    // Інтерфейс каже "ЩО" клас вміє робити, але не каже "ЯК".
    // Це дозволяє нам дотримуватися SRP (кожен інтерфейс має 1 зону відповідальності).

    public interface IOrderValidator
    {
        bool IsValid(Order order);
    }

    public interface IOrderRepository
    {
        void Save(Order order);
    }

    public interface IEmailService
    {
        void SendOrderConfirmation(Order order);
    }

    // 3. РЕАЛІЗАЦІЯ (ПОЛІМОРФІЗМ)
    // [ООП: Поліморфізм]
    // Ми створюємо конкретні класи, які виконують умови інтерфейсів.
    // Якщо треба буде змінити логіку (наприклад, писати в реальну БД, а не в консоль),
    // ми просто створимо новий клас, який реалізує IOrderRepository.

    // Реалізація валідації
    public class SimpleOrderValidator : IOrderValidator
    {
        public bool IsValid(Order order)
        {
            // Бізнес-правило: замовлення не може бути безкоштовним або від'ємним
            return order.TotalAmount > 0;
        }
    }

    // Реалізація збереження даних (імітація бази даних)
    public class InMemoryOrderRepository : IOrderRepository
    {
        public void Save(Order order)
        {
            Console.WriteLine($"[Database] Замовлення #{order.Id} збережено (SQL Insert...).");
        }
    }

    // Реалізація відправки пошти (імітація SMTP)
    public class ConsoleEmailService : IEmailService
    {
        public void SendOrderConfirmation(Order order)
        {
            Console.WriteLine($"[Email] Лист надіслано для {order.CustomerName}.");
        }
    }


    // 4. БІЗНЕС-ЛОГІКА (СЕРВІС)
    // [Патерн: Dependency Injection (Впровадження залежностей)]
    // Цей клас не створює об'єкти через 'new'. Він отримує готові інструменти
    // через конструктор. Це робить код гнучким.

    public class OrderService
    {
        // Поля приватні (Encapsulation), щоб ніхто ззовні не зламав логіку сервісу
        private readonly IOrderValidator _validator;
        private readonly IOrderRepository _repository;
        private readonly IEmailService _emailService;

        // Конструктор: "Дайте мені будь-який валідатор, будь-яку базу і будь-яку пошту"
        public OrderService(IOrderValidator validator, IOrderRepository repository, IEmailService emailService)
        {
            _validator = validator;
            _repository = repository;
            _emailService = emailService;
        }

        public void ProcessOrder(Order order)
        {
            Console.WriteLine($"\n--- Обробка замовлення #{order.Id} ---");

            // 1. Використовуємо абстракцію для перевірки
            if (!_validator.IsValid(order))
            {
                Console.WriteLine($"[Помилка] Валідація не пройшла. Сума: {order.TotalAmount}");
                return;
            }

            // 2. Використовуємо абстракцію для збереження
            _repository.Save(order);

            // 3. Використовуємо абстракцію для пошти
            _emailService.SendOrderConfirmation(order);

            // Оновлюємо стан об'єкта
            order.Status = "Processed";
            Console.WriteLine("[Info] Замовлення успішно завершено.");
        }
    }

    // 5. ТОЧКА ВХОДУ
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // [Композиція]
            // Тут ми збираємо нашу програму, як конструктор LEGO.
            // Ми створюємо конкретні реалізації інтерфейсів.
            IOrderValidator myValidator = new SimpleOrderValidator();
            IOrderRepository myDb = new InMemoryOrderRepository();
            IEmailService myMail = new ConsoleEmailService();

            // Впроваджуємо залежності в сервіс
            OrderService service = new OrderService(myValidator, myDb, myMail);

            // Тест 1: Правильне замовлення
            Order goodOrder = new Order(1, "Андрій", 1000);
            service.ProcessOrder(goodOrder);

            // Тест 2: Неправильне замовлення
            Order badOrder = new Order(2, "Бот", -50);
            service.ProcessOrder(badOrder);

            Console.ReadLine();
        }
    }
}