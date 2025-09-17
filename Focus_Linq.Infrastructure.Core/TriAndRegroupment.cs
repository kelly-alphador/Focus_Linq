using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Focus_Linq.Domaine.Core;

namespace Focus_Linq.Infrastructure.Core
{
    public class TriAndRegroupment
    {
        //Tri par prix : Triez la liste de produits par prix en ordre croissant.
        public List<Product> TriParPrixCroissant(List<Product> product)
        {
          
            return product.OrderBy(p=>p.Price).ToList();

        }
        //Tri inverse par nom : Triez les produits par leur nom en ordre décroissant.
        public List<Product> TriInverseParNom(List<Product> product) 
        {
            return product.OrderByDescending(p=>p.Name).ToList();
        }
        //Tri multi-critères : Triez d'abord les produits par CategoryId (croissant), puis par Price (décroissant) à l'intérieur de chaque catégorie.
        public List<Product> TriMultiCritere(List<Product> product) 
        {
            return product.OrderBy(p=>p.IdCategory).ThenByDescending(p=>p.Price).ToList();
        }
        //Regroupement par catégorie : Regroupez la liste de produits par CategoryId.
        public List<RegroupementParProduct> RegroupementParProducts(List<Product> product)
        {
            return product
              .GroupBy(p => p.CategoryId)
              .Select(g => new RegroupementParProduct
              {
                  IdCategory = g.Key,
                  Products = g.ToList()
              })
              .ToList();
        }
        //Regroupement et comptage : Pour chaque groupe de l'exercice précédent, comptez le nombre de produits.
        public List<RegroupmentComptagecs> RegroupementComptage(List<Product> product) 
        {
            return product.GroupBy(p => p.CategoryId)
                .Select(g => new RegroupmentComptagecs
                {
                    IdCategory = g.Key,
                    Products = g.ToList(),
                    nombre=g.Count()
                }).ToList();

        }
    }
}
