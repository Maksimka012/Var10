using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Timers;

namespace Parser
{
    internal class Program
    {
        public static float TimeUpdate = 60;
        public static int Month = 1;
        public static string Url = "https://pgsha.ru/today/news";
        public static List<News> News = new List<News>();
        public static System.Timers.Timer Timer;
        public static Stream file = File.Create("debug.txt");
        public static TextWriterTraceListener listner = new TextWriterTraceListener(file);

        public static async Task Main(string[] args)
        {
            Trace.Listeners.Add(listner);
            Trace.AutoFlush = true;

            Console.WriteLine("Введите частоту");
            string timeUpdate = Console.ReadLine();
            if (timeUpdate != "")
                TimeUpdate = Convert.ToInt32(timeUpdate);

            Console.WriteLine("Введите период");
            string period = Console.ReadLine();
            if (period != "")
                Month = Convert.ToInt32(period);

            Timer = new System.Timers.Timer(TimeUpdate * 1000);
            Timer.Elapsed += TimerTick;
            Timer.Start();

            AsyncGetContent();

            Console.Read();
        }

        public static void TimerTick(object sender, ElapsedEventArgs e)
        {
            AsyncGetContent();
        }
        public static async void AsyncGetContent()
        {
            string Content = await GetContent();
            ParseContent(Content);
        }

        public static async Task<string> GetContent()
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string content = await reader.ReadToEndAsync();
                        Trace.WriteLine("Получение контента");
                        return content;
                    }
                }
            } catch (Exception ex)
            {
                Trace.WriteLine("Ошибка получения контента");
                return null;
            }
        }
        public static void ParseContent(string content)
        {
            try
            {
                News.Clear();
                HtmlDocument htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(content);
                var doc = htmlDocument.DocumentNode;

                var ListNews = doc.SelectNodes("//div[@class='list-entry card mb-3']");

                foreach(var item in ListNews)
                {
                    string name = item.SelectSingleNode(".//h5[@class='mb-2']").InnerText;
                    string desc = item.SelectSingleNode(".//div").InnerText;
                    string src = item.SelectSingleNode(".//a").GetAttributeValue("href", "");
                    string date = item.SelectSingleNode(".//small[contains(@class, 'text-muted')]").InnerText;
                    string imrSrc = item.SelectSingleNode(".//div[contains(@class, 'rounded news-image')]").GetAttributeValue("style","");

                    imrSrc = imrSrc.Replace("background-image: url('", "");
                    imrSrc = imrSrc.Replace("&quot;);", "");
                    imrSrc = "https://pgsha.ru"+imrSrc;

                    DateTime nDate = DateTime.ParseExact(date, "d MMMM yyyy 'года'", new CultureInfo("RU-ru"));
                    //string parseString = ($"Название: {name}\nОписание: {desc}\nСсылка на новость: {src}\nДата: {nDate}\nСсылка на картинку: {imrSrc}");
                    //Console.WriteLine(parseString);

                    News nNew = new News() { 
                        Name = name,    
                        Description = desc,
                        Src = src,
                        Date = nDate,
                        ImgSrc = imrSrc
                    };
                    News.Add(nNew);
                }

            } catch (Exception ex)
            {

            }
        }
    }
}