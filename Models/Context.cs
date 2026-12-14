using System;
using obuv.Entities; // Если папка Entities в пространстве имен obuv.Entities

namespace obuv.Models
{
    public class Context
    {
        // Укажите точное название вашего класса контекста из папки Entities (например, DbDeFdbContext или ObuvContext)
        public static ShoeStoreContext Connect = new ShoeStoreContext(); 
    }
}
