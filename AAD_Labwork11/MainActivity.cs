using Android.App;
using Android.Content;
using Android.OS;
using Android.Widget;
using Android.Net;
using Uri = System.Uri;

namespace AAD_Labwork11
{
	[Activity(Label = "Лабораторная №11", MainLauncher = true)]
	public class MainActivity : Activity
	{
		private EditText txtAddress;
		private EditText txtLatitude;
		private EditText txtLongitude;
		private Button btnSearchMap;
		private Button btnStreetView;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_main);

			txtAddress = FindViewById<EditText>(Resource.Id.txtAddress);
			txtLatitude = FindViewById<EditText>(Resource.Id.txtLatitude);
			txtLongitude = FindViewById<EditText>(Resource.Id.txtLongitude);
			btnSearchMap = FindViewById<Button>(Resource.Id.btnSearchMap);
			btnStreetView = FindViewById<Button>(Resource.Id.btnStreetView);

			btnSearchMap.Click += OnSearchMapClick;
			btnStreetView.Click += OnStreetViewClick;
		}

		private void OnSearchMapClick(object sender, EventArgs e)
		{
			string address = txtAddress.Text?.Trim();
			string latText = txtLatitude.Text?.Trim();
			string lngText = txtLongitude.Text?.Trim();

			string geoUri;

			// Приоритет: если указан адрес — используем ?q=...
			if (!string.IsNullOrEmpty(address))
			{
				// Заменяем пробелы на "+", как в URI
				string encodedQuery = Uri.EscapeDataString(address);
				geoUri = $"geo:0,0?q={encodedQuery}&z=15";
			}
			else if (!string.IsNullOrEmpty(latText) && !string.IsNullOrEmpty(lngText) &&
					 double.TryParse(latText, out double lat) &&
					 double.TryParse(lngText, out double lng))
			{
				geoUri = $"geo:{lat},{lng}?z=15";
			}
			else
			{
				Toast.MakeText(this, "Введите адрес или корректные координаты.", ToastLength.Short).Show();
				return;
			}

			try
			{
				var uri = Android.Net.Uri.Parse(geoUri);
				var intent = new Intent(Intent.ActionView, uri);
				intent.SetPackage("com.google.android.apps.maps"); // Опционально: принудительно Maps
				StartActivity(intent);
				
			}
			catch (Exception ex)
			{
				Toast.MakeText(this, $"Ошибка: {ex.Message}", ToastLength.Long).Show();
			}
		}

		private void OnStreetViewClick(object sender, EventArgs e)
		{
			string latText = txtLatitude.Text?.Trim();
			string lngText = txtLongitude.Text?.Trim();

			if (string.IsNullOrEmpty(latText) || string.IsNullOrEmpty(lngText) ||
				!double.TryParse(latText, out double lat) ||
				!double.TryParse(lngText, out double lng))
			{
				Toast.MakeText(this, "Для Street View нужны координаты (широта и долгота).", ToastLength.Short).Show();
				return;
			}
			//lat = 55.753960;
			//lng = 37.620393;

			// Формат: google.streetview:cbll=lat,lng&cbp=1,yaw,,pitch,zoom&mz=mapZoom
			// Пример: yaw=0 (направление на север), pitch=0 (горизонт), zoom=2.0, mz=19
			string streetViewUri = $"google.streetview:cbll={lat},{lng}&cbp=1,0,,0,2.0&mz=19";

			try
			{
				var uri = Android.Net.Uri.Parse(streetViewUri);
				var intent = new Intent(Intent.ActionView, uri);
				StartActivity(intent);
			}
			catch (Exception ex)
			{
				Toast.MakeText(this, $"Ошибка Street View: {ex.Message}", ToastLength.Long).Show();
			}
		}
	}
}