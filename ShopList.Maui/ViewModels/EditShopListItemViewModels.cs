using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;

namespace ShopList.Maui.ViewModel
{
    public partial class EditShopListItemViewModel
        : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]

        private ShopListItem _item;

        protected Func<ShopListItem, Task> ParentRefreshAction {  get; set; }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem) item;
            }
            if(query.TryGetValue("ParentRefreshAction", out var parentRefreshAction))
            {
                ParentRefreshAction = (Func<ShopListItem, Task>) parentRefreshAction;
            }
        }
        
        [RelayCommand]

        public async Task TaskAsync()
        {
            //Aqui vamos a guardar el nuevo 
            await AppSQLiteDatabase.AddAsync(Item);

            //Actualiza el ObservableCollection del MainViewModels
            await ParentRefreshAction(Item);

            //Regresar a la pantalla principal 
            await Shell.Current.GoToAsync("..");
        }

    }
}
