using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz1HW
{
    internal class HOMEWORK_INTERFACES
    {
        // Відповідає тільки за парсинг JSON
        public interface IOrderParser
        {
            OrderDto Parse(string json);
        }


        // Відповідає тільки за вивід даних (розділення логіки і UI)       
        public interface IOrderPrinter
        {
            void Print(OrderDto order);
        }

        
    }
}
