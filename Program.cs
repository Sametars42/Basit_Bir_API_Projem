// Basit API Projem

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var kisiler = new List<Kisi>
{
    new(1, "Samet", "Konya"),
    new(2, "Ayse", "Bursa"),
    new(3, "Buğra", "Ankara"),
    new(4, "Selinay", "Afyon"),
    new(5, "Bilal", "Bursa"),
    new(6, "Sude", "İzmir"),
    new(7, "Yasemin", "Muş"),
    new(8, "Tarık", "Adana"),
    new(9, "Fatma", "Konya"),
    new(10, "Furkan", "Gebze")

};

// Kullanicilara yardim Kismi
app.MapGet("/", () => new
{
    mesaj = "Kişiler API' si Çalışıyor",
    endpoints = new[]
    {
        "GET /kisiler -> Tum kisileri listeler",
        "GET /kisiler/{id} -> ID'ye gore tek kisi getirir",
        "POST /kisiler -> Yeni kisi ekler (JSON: {\"ad\":\"Veli\",\"sehir\":\"Izmir\"})",
        "DELETE /kisiler/{id} -> ID'ye gore kisi siler"
    }
});

// Tum kisileri getirir
app.MapGet("/kisiler", () => Results.Ok(kisiler));

// Tek kisiyi getirir
app.MapGet("/kisiler/{id:int}", (int id) =>
{
    var kisi = kisiler.FirstOrDefault(k => k.Id == id);
    return kisi is not null ? Results.Ok(kisi) : Results.NotFound("Kisi bulunamadi");
});

// Yeni kisi ekler
app.MapPost("/kisiler", (YeniKisiDto yeni) =>
{
    var yeniId = kisiler.Count > 0 ? kisiler.Max(k => k.Id) + 1 : 1;
    var kisi = new Kisi(yeniId, yeni.Ad, yeni.Sehir);
    kisiler.Add(kisi);
    return Results.Created($"/kisiler/{kisi.Id}", kisi);
});

// Kisi siler
app.MapDelete("/kisiler/{id:int}", (int id) =>
{
    var kisi = kisiler.FirstOrDefault(k => k.Id == id);
    if (kisi is null) return Results.NotFound("Kisi bulunamadi");

    kisiler.Remove(kisi);
    return Results.Ok($"{kisi.Ad} silindi");
});

app.Run();

record Kisi(int Id, string Ad, string Sehir);
record YeniKisiDto(string Ad, string Sehir);
