using System.Text;
using System.Text.Json;

namespace sgudinoS7;

public partial class EditStudentPage : ContentPage
{
	private const string URL = "http://192.168.1.8:8080";
	private readonly HttpClient cliente = new HttpClient();
	private Student _student;

	public EditStudentPage(Student student)
	{
		InitializeComponent();
		_student = student;
		NameEntry.Text = student.name;
		AgeEntry.Text = student.age.ToString();
		EmailEntry.Text = student.email;
	}

	private async void OnUpdateClicked(object sender, EventArgs e)
	{
		_student.name = NameEntry.Text;
		_student.age = int.Parse(AgeEntry.Text);
		_student.email = EmailEntry.Text;

		var json = JsonSerializer.Serialize(_student);
		var content = new StringContent(json, Encoding.UTF8, "application/json");

		var response = await cliente.PutAsync($"{URL}/students/{_student.id}", content);

		if (response.IsSuccessStatusCode)
		{
			await Navigation.PopAsync();
		}
		else
		{
			await DisplayAlertAsync("Error", "No se pudo actualizar el estudiante", "OK");
		}
	}
}