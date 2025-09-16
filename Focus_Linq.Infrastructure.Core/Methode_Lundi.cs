using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Focus_Linq.Domaine.Core;
using static System.Net.Mime.MediaTypeNames;

namespace Focus_Linq.Infrastructure.Core
{
    public class Methode_Lundi
    {
        //Filtrer les produits chers : Utilisez Where pour sélectionner
        //les produits dont le prix est supérieur à 100.
        public List<Product> ProduitSupCent(List<Product> products) 
        {
            return  products.Where(p=>p.Price>100).ToList();
        }
        //Projection de noms : Utilisez Select pour créer une nouvelle liste
        //contenant uniquement les noms des produits.
        public List<ProductDTO> NomProduit(List<Product> products) 
        {
            
            return products.Select(p=>new ProductDTO { 
                Nom=p.Name,
            }).ToList();
        }
        //Filtrer par catégorie : Sélectionnez tous les produits dont la CategoryId est égale à 2.
        public List<Product> ProduitParCategorie2(List<Product> products) 
        {
            return products.Where(p=>p.CategoryId==2).ToList();
        }
        //Projection anonyme : Créez une requête qui sélectionne un type anonyme contenant
        //uniquement le nom et le prix des produits.
        public List<NomPrixProduct> ProduitNomPrix(List<NomPrixProduct> products) 
        {
            return products.Select(p=>new NomPrixProduct 
            {
                Name=p.Name,
                Price=p.Price,
            }).ToList() ;
        }
        //Filtrage et projection combinés : Combinez Where et Select pour
        //obtenir une liste des noms de produits dont le prix est inférieur à 50.
        public List<string> NomProduitInf50(List<Product> products) 
        {
            return products.Where(p=>p.Price<50).Select(p=>p.Name).ToList();
        }
    }
}
