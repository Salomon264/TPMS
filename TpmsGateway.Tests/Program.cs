// Самопроверка протокола без внешних пакетов (NuGet в некоторых средах недоступен).
// Запуск: dotnet run --project TpmsGateway.Tests
using TpmsGateway.Protocol;

const string ArticleFrameHex = "15B937740C833C18025C";
var now = new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.FromHours(5));
int failed = 0;

void Check(string name, bool ok)
{
    Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name}");
    if (!ok) failed++;
}

var article = Convert.FromHexString(ArticleFrameHex);

Check("CRC-8 совпадает с кадром",
    Crc8.Compute(article.AsSpan(0, 9)) == article[9]);

var r = TpmsFrameParser.Parse(article, now);
Check("разбор: CRC ok", r.CrcOk);
Check("разбор: датчик 3774", r.SensorId == "3774");
Check("разбор: колесо 3", r.WheelIndex == 3);
Check("разбор: давление 2.19 бар", r.PressureBar == 2.19);
Check("разбор: температура 24 °C", r.TemperatureC == 24);

Check("сборка совпадает с кадром",
    Convert.ToHexString(TpmsFrameBuilder.Build(0x3774, 3, 316, 24, 0x02)) == ArticleFrameHex);

var cold = TpmsFrameBuilder.Build(0x3774, 0, 200, -4, 0);
Check("отрицательная температура", TpmsFrameParser.Parse(cold, now).TemperatureC == -4);

var zero = TpmsFrameBuilder.Build(0x1234, 1, 97, 20, 0);
Check("давление 0 при ADC=97", TpmsFrameParser.Parse(zero, now).PressureBar == 0.0);

var corrupted = (byte[])article.Clone();
corrupted[7] ^= 0x01;
Check("испорченный кадр не проходит CRC", !TpmsFrameParser.Parse(corrupted, now).CrcOk);

bool threw(Func<object> f)
{
    try { f(); return false; } catch (FormatException) { return true; }
}
Check("неверная длина → FormatException", threw(() => TpmsFrameParser.Parse(new byte[9], now)));

var badSync = (byte[])article.Clone();
badSync[0] = 0x00;
Check("неверное синхрослово → FormatException", threw(() => TpmsFrameParser.Parse(badSync, now)));

Console.WriteLine(failed == 0 ? "\nВсе проверки пройдены." : $"\nПровалено: {failed}");
return failed == 0 ? 0 : 1;
