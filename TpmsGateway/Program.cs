using System.Text.Json;
using Microsoft.Extensions.Options;
using TpmsGateway.Options;
using TpmsGateway.Radio;
using TpmsGateway.Realtime;
using TpmsGateway.Services;
using TpmsGateway.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<TpmsOptions>(builder.Configuration.GetSection(TpmsOptions.SectionName));
builder.Services.AddSingleton<ReadingStore>();
builder.Services.AddSingleton<ReadingBroadcaster>();
builder.Services.AddSingleton<JsonLinesReadingWriter>();

builder.Services.AddSingleton<IFrameSource>(sp =>
{
    var opt = sp.GetRequiredService<IOptions<TpmsOptions>>().Value;
    return opt.Source switch
    {
        "Simulator" => new SimulatedFrameSource(TimeSpan.FromSeconds(opt.SimulatorIntervalSeconds), opt.SimulatorTowerHeightsM.Length > 0 ? opt.SimulatorTowerHeightsM : new[] { 5.0 }),
        "Stdin" => new HexLineFrameSource(Console.In),
        "Tcp" => new TcpFrameSource(opt.TcpHost, opt.TcpPort),
        _ => throw new InvalidOperationException($"Неизвестный источник кадров: {opt.Source}")
    };
});

builder.Services.AddHostedService<TpmsReceiverService>();

builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseWebSockets();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
