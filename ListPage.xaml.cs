using HaraAndradaIarinaLab7.Models;

namespace HaraAndradaIarinaLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList) this.BindingContext)
        {
            BindingContext = new Product()
        });

    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        Product product = listView.SelectedItem as Product;

        if (product == null)
        {
            await DisplayAlert("Aten?ie", "Selecteaz? un produs din list? pentru a-l ?terge.", "OK");
            return;
        }

        var shopList = BindingContext as ShopList;

        if (shopList != null)
        {
            await App.Database.DeleteListProductAsync(shopList.ID, product.ID);

            listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);

            listView.SelectedItem = null;
        }
    }
}