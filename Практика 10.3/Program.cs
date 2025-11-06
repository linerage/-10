using System;

namespace Device
{
    public class Device
    {
        private string brand;
        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }
        public Device(string brand)
        {
            Brand = brand;
        }
        public void PowerOn()
        {
            Console.WriteLine($"{brand} включён");
        }
    }
    public class Laptop : Device
    {
        private int ram;
        private int battery;
        public int Ram
        {
            get { return ram; }
            set
            {
                if (value < 1 || value > 64)
                    throw new ArgumentException("ОЗУ должно быть от 1 до 64");
                ram = value;
            }
        }
        public int Battery
        {
            get { return battery; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Заряд батареи должен быть от 0 до 100");
                battery = value;
            }
        }
        public Laptop(string brand, int ram, int battery) : base(brand)
        {
            Ram = ram;
            Battery = battery;
        }
        public void Work()
        {
            Console.WriteLine($"Ноутбук {Brand} ОЗУ: {ram} ГБ заряд: {battery}%");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Laptop laptop = new Laptop("Dell", 16, 85);
            laptop.PowerOn();
            laptop.Work();
            try
            {
                Laptop invalidLaptop = new Laptop("HP", 0, 50);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}