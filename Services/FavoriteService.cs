using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyCoverter.Services
{
    public class FavoriteService
    {
       
   

        
            private List<Tuple<string, string>> favorites;

            public FavoriteService()
            {
                favorites = new List<Tuple<string, string>>();
            }

            public bool AddFavorite(string from, string to)
            {
                foreach (var item in favorites)
                {
                    if (item.Item1 == from && item.Item2 == to)
                    {
                        return false;
                    }
                }

                favorites.Add(Tuple.Create(from, to));
                return true;
            }

            public bool RemoveFavorite(string from, string to)
            {
                Tuple<string, string> favorite = Tuple.Create(from, to);
                return favorites.Remove(favorite);
            }

            public List<Tuple<string, string>> GetAll()
            {
                return new List<Tuple<string, string>>(favorites);
            }

            public void ClearAll()
            {
                favorites.Clear();
            }
        
    }


}

