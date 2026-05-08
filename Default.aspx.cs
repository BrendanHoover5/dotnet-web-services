
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace WebBrowserApp
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Call the temperature fetching function on page load.
                FetchTemperature();
            }
        }

        protected async void btnGo_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text;

            // Ensure URL starts with "http://" or "https://"
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "http://" + url;  // Append http:// if no protocol provided
            }

            // Fetch the HTML content asynchronously
            string htmlContent = await FetchHtmlContent(url);

            // Display the HTML content in the TextBox
            txtHtmlContent.Text = htmlContent;
        }

        // Fetch the HTML content using HttpClient
        private async Task<string> FetchHtmlContent(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();  // Throw if not success
                    return await response.Content.ReadAsStringAsync();
                }
                catch (Exception ex)
                {
                    return "Error fetching page: " + ex.Message;
                }
            }
        }

        // Function to fetch temperature using an API (placeholder URL used here)
        private async Task FetchTemperature()
        {
            string city = "Tempe";  
            string apiKey = "eec9a661dc33d375b3956f1fa7fe53b6";  // Replace with your OpenWeather API key
            string apiUrl = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";  // Fetch temperature in Celsius

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrl);
                    response.EnsureSuccessStatusCode();

                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    // Parse JSON response
                    JObject weatherData = JObject.Parse(jsonResponse);
                    string temperature = weatherData["main"]["temp"].ToString();  // Fetch temperature in Celsius
                    string location = weatherData["name"].ToString();  // Fetch location name

                    // Display the temperature
                    lblTemperature.Text = $"Current temperature in {location}: {temperature} °C";
                }
                catch (HttpRequestException ex)
                {
                    lblTemperature.Text = $"Error fetching temperature: {ex.Message}";
                }
                catch (Exception ex)
                {
                    lblTemperature.Text = $"General Error: {ex.Message}";
                }
            }
        }


        protected void btnAdd_Click(object sender, EventArgs e)
        {
            double num1, num2;
            if (double.TryParse(txtNum1.Text, out num1) && double.TryParse(txtNum2.Text, out num2))
            {
                double result = num1 + num2;
                lblCalcResult.Text = $"Result: {num1} + {num2} = {result}";
            }
            else
            {
                lblCalcResult.Text = "Invalid input. Please enter valid numbers.";
            }
        }

        protected void btnSubtract_Click(object sender, EventArgs e)
        {
            double num1, num2;
            if (double.TryParse(txtNum1.Text, out num1) && double.TryParse(txtNum2.Text, out num2))
            {
                double result = num1 - num2;
                lblCalcResult.Text = $"Result: {num1} - {num2} = {result}";
            }
            else
            {
                lblCalcResult.Text = "Invalid input. Please enter valid numbers.";
            }
        }

        protected void btnMultiply_Click(object sender, EventArgs e)
        {
            double num1, num2;
            if (double.TryParse(txtNum1.Text, out num1) && double.TryParse(txtNum2.Text, out num2))
            {
                double result = num1 * num2;
                lblCalcResult.Text = $"Result: {num1} * {num2} = {result}";
            }
            else
            {
                lblCalcResult.Text = "Invalid input. Please enter valid numbers.";
            }
        }

        protected void btnDivide_Click(object sender, EventArgs e)
        {
            double num1, num2;
            if (double.TryParse(txtNum1.Text, out num1) && double.TryParse(txtNum2.Text, out num2))
            {
                if (num2 != 0)
                {
                    double result = num1 / num2;
                    lblCalcResult.Text = $"Result: {num1} / {num2} = {result}";
                }
                else
                {
                    lblCalcResult.Text = "Cannot divide by zero.";
                }
            }
            else
            {
                lblCalcResult.Text = "Invalid input. Please enter valid numbers.";
            }
        } 

    }
}
