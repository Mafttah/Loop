using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestRedis.Console.Models;
public class Kitap
{
    public string Adi { get; set; }
    public string Yazar { get; set; }
    public int Sayfa { get; set; }
    public string Turu { get; set; }
}
