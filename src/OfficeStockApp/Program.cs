namespace OfficeStockApp;

class Furniture
{
    public Guid Id { get; } = Guid.NewGuid();
    private string _name = "";
    private string _manufacturer = "";
    private double _height;
    private double _width;
    private double _weight;
    private decimal _price;

    public Furniture(string name, string manufacturer, double height, double width, double weight, decimal price)
    {
        this.Name = name;
        this.Manufacturer = manufacturer;
        this.Height = height;
        this.Width = width;
        this.Weight = weight;
        this.Price = price;
    }

    public Furniture() { }

    public string Name
    {
        get { return this._name; }
        set 
        { 
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Наименование продукции не может быть пустым!");
            this._name = value.Trim(); 
        }
    }

    public string Manufacturer
    {
        get { return this._manufacturer; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название производителя обязательно.");
            this._manufacturer = value.Trim();
        }
    }

    public double Height
    {
        get { return this._height; }
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Высота мебели должна быть больше нуля!");
            this._height = value;
        }
    }

    public double Width
    {
        get { return this._width; }
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Ширина мебели должна быть больше нуля!");
            this._width = value;
        }
    }

    public double Weight
    {
        get { return this._weight; }
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Вес мебели должен быть больше нуля!");
            this._weight = value;
        }
    }

    public decimal Price
    {
        get { return this._price; } 
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Стоимость мебели должна быть больше нуля!");
            this._price = value;
        } 
    }
}

class Program
{   
    static void Main(string[] args)
    {
        Furniture desk = new Furniture("Стол компьютерный", "Cougar", 78.00, 150.00, 30, 13999.99m);

        System.Console.WriteLine($"===== Информация о продукции ===== \n\nИдентификатор:\t{desk.Id}\nНаименование:\t{desk.Name}\nПроизводитель:\t{desk.Manufacturer}\nВысота (см.):\t{desk.Height}\nШирина (см):\t{desk.Width}\nВес (кг.):\t{desk.Weight}\nСтоимость:\t{desk.Price} руб.\n");
    
        Furniture chair = new Furniture("Кресло офисное", "DXRacer", 137.00, 68.00, 20.20, 23999.99m);
        
        System.Console.WriteLine($"===== Информация о продукции ===== \n\nИдентификатор:\t{chair.Id}\nНаименование:\t{chair.Name}\nПроизводитель:\t{chair.Manufacturer}\nВысота (см.):\t{chair.Height}\nШирина (см.):\t{chair.Width}\nВес (кг.):\t{chair.Weight}\nСтоимость:\t{chair.Price} руб.\n");    
    }
}
