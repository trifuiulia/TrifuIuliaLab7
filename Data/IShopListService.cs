using System;
using System.Collections.Generic;
using System.Text;
using TrifuIuliaLab7.Models;

namespace TrifuIuliaLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task SaveShopListAsync(ShopList slist);
    Task DeleteShopListAsync(ShopList slist);
}
