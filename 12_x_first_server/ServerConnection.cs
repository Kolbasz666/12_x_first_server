using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace _12_x_first_server
{
    public class ServerConnection
    {
        //httpClient: egy class, megosztja a tulajdonságait a függvények között
        //ezzel szemben a fetch csak egy függvény
        HttpClient client = new HttpClient();
        //paraméteres konstruktor: paraméter - a szerver címe, http:// kezdődéssel
        public ServerConnection(string url)
        {
            //Ez lesz az ahol a httpClientnek beállítódik a kezdő URL címe, innentől a lekérdezések csak hozzáfűznek az alap URL-hez
            client.BaseAddress = new Uri(url);
        }
        //azért async, mert van benne await, ezért kötelező az async megjelölés
        public async Task<CPU> GetCPU()
        {
            //nem biztos hogy a szerver létezik vagy helyes választ fog adni
            try
            {
                //egyenlő a const response = await fetch('/cpu')
                //get lekérést küld async módon a szerver felé
                HttpResponseMessage response = await client.GetAsync("/cpu");
                //Kiolvassa a response-ből a megérkezett üzenetet, async módon,
                //!!!string típusba!!!
                string result = await response.Content.ReadAsStringAsync();
                //200-299 státusz kódig fogad el, különben hibát dob
                response.EnsureSuccessStatusCode();

                //már tudjuk hogy van üzenet és jó a státusz kód

                //megkapott üzenet eredeti formában
                Console.WriteLine(result);

                //konvertálás       JSON.Parse()
                CPU resultCPU = JsonSerializer.Deserialize<CPU>(result);
                return resultCPU;

            }
            catch (Exception e)
            {
                //kiírjuk a hibát ha van
                Console.WriteLine(e.Message);
            }
            //null, hogy jelezze hogy nincs beolvasott CPU
            return null;
        }
    }
}
