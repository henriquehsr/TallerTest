namespace TechTallerTest
{
    public class DataBaseProduct
    {
        public IList<Products> GetProducts() {

            IList<Products> list = new List<Products>();

            Products prod1 = new Products();
            prod1.id = 1;
            prod1.Name = "Product_1";
            prod1.Descripton = "Product Number 1";

            list.Add(prod1);

            Products prod2 = new Products();
            prod2.id = 2;
            prod2.Name = "Product_2";
            prod2.Descripton = "Product Number 2";

            list.Add(prod2);


            Products prod3 = new Products();
            prod3.id = 3;
            prod3.Name = "Product_3";
            prod3.Descripton = "Product Number 3";

            list.Add(prod3);


            return list; 
        
        
        }
            
    }
}
