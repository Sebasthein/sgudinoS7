using System.Text;
using System.Text.Json;

namespace sgudinoS7;

public partial class AddStudentPage : ContentPage
{
	private const string URL = "http://192.168.1.8:8080";
	private readonly HttpClient cliente = new HttpClient();

	public AddStudentPage()
	{
		InitializeComponent();
	}

	private async void OnSaveClicked(object sender, EventArgs e)
	{
		var student = new Student
		{
			name = NameEntry.Text,
			age = int.Parse(AgeEntry.Text),
			email = EmailEntry.Text
		};

		var json = JsonSerializer.Serialize(student);
		var content = new StringContent(json, Encoding.UTF8, "application/json");

		var response = await cliente.PostAsync(URL + "/students", content);

		if (response.IsSuccessStatusCode)
		{
			await Navigation.PopAsync();
		}
		else
		{
			await DisplayAlertAsync("Error", "No se pudo guardar el estudiante", "OK");
		}
	}
}