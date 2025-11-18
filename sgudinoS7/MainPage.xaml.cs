using System.Collections.ObjectModel;
using System.Text.Json;

namespace sgudinoS7;

public partial class MainPage : ContentPage
{

	private const string URL = "http://192.168.1.8:8080";
	private readonly HttpClient cliente = new HttpClient();
	private ObservableCollection<Student> _students;

	public async void mostrar()
	   {
			var content = await cliente.GetStringAsync(URL + "/students");
			List<Student>? lista = JsonSerializer.Deserialize<List<Student>>(content);

			if (lista != null)
			{
				_students = new ObservableCollection<Student>(lista);
				listEstudiantes.ItemsSource = _students;
			}
	   }

	   private async void OnAddStudentClicked(object sender, EventArgs e)
	   {
	       await Navigation.PushAsync(new AddStudentPage());
	   }

	   private async void OnEditClicked(object sender, EventArgs e)
	   {
	       var button = sender as Button;
	       var student = button?.CommandParameter as Student;
	       if (student != null)
	       {
	           await Navigation.PushAsync(new EditStudentPage(student));
	       }
	   }

	   private async void OnDeleteClicked(object sender, EventArgs e)
	   {
	       var button = sender as Button;
	       var student = button?.CommandParameter as Student;
	       if (student != null)
	       {
	           var confirm = await DisplayAlertAsync("Confirmar", $"¿Eliminar a {student.name}?", "Sí", "No");
	           if (confirm)
	           {
	               var response = await cliente.DeleteAsync($"{URL}/students/{student.id}");
	               if (response.IsSuccessStatusCode)
	               {
	                   mostrar(); // Refresh list
	               }
	               else
	               {
	                   await DisplayAlertAsync("Error", "No se pudo eliminar el estudiante", "OK");
	               }
	           }
	       }
	   }

	public MainPage()
	{
		InitializeComponent();
		_students = new ObservableCollection<Student>();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		mostrar();
	}
}
