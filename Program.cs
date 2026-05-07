using Interfaccia.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Inniezione delle dipendenze
// sempre prima del builder.Build() aggiungo i servizi che mi servono, in questo caso il servizio che implementa l'interfaccia ICalcolatrice2
//le differenze tra i tre tipi di servizi sono:
//AddSingleton: crea un'unica istanza dell'oggetto che viene condivisa tra tutte le richieste
//AddScoped: crea un'istanza dell'oggetto per ogni richiesta 
//AddTransient: crea una nuova istanza dell'oggetto ogni volta che viene richiesta (allo stesso tempo) 
//(si creano i context per ogni richiesta, in questo modo si evitano problemi di concorrenza tra le richieste
//=> più memoria, più tempo di esecuzione, ma più sicurezza e affidabilità)
//====> x prog delicati ==> singleton, (firma di documenti, gestione di dati sensibili, ecc)
//====> x prog che gestiscono dati sensibili ==> scoped,(ricerca di dati, gestione di sessioni, ecc)
//====> x prog che gestiscono dati semplici e non sensibili, non pesanti==> transient 
//quasi sempre si usa SCOPED
//builder.Services.AddSingleton<ICalcolatrice2, Calcolatrice2>(); //aggiungo anche la classe, in questo modo posso usarla anche nei controller che non usano l'interfaccia, come StandardController
builder.Services.AddScoped<ICalcolatrice2, Calcolatrice2>(); //il primo parametro è l'interfaccia, il secondo è la classe che implementa quell'interfaccia, in questo modo quando qualcuno chiede un oggetto di tipo ICalcolatrice2, il sistema gli fornisce un oggetto di tipo Calcolatrice2
//builder.Services.AddTransient<ICalcolatrice2, Calcolatrice2>(); //aggiungo anche la classe, in questo modo posso usarla anche nei controller che non usano l'interfaccia, come StandardController

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
