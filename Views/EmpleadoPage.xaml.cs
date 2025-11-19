using MauiAppCRUD.ViewModels;

namespace MauiAppCRUD.Views;

public partial class EmpleadoPage : ContentPage
{
	public EmpleadoPage(EmpleadoViewModel viewModel)
	{
		InitializeComponent();

		BindingContext = viewModel;
	}
}