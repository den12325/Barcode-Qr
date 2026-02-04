using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductLibrary
{
    public class HeaterProduct : Product
    {
        public int Price { get; set; }

        public string Color { get; set; }

        public double Power { get; set; }

        public HeaterProduct(int id, string name, int price, double power, string color) : base(id, name)
        {
            Color = color;
            Power = power;
            Price = price;
        }
        protected override string ProductType => "Нагревательный прибор";
        protected override string GetInfo()
        {
            return $"Цена: {Price}\nЦвет: {Color}\nМощность: {Power}";
        }

    }

}
