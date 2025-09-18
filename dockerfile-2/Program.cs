var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/hello", () => Results.Ok(new { message = "Hello, World from Docker!" }));

// /roman/{n} -> convierte n (1..3999) a número romano
app.MapGet("/roman/{n:int}", (int n) =>
{
    if (n < 1 || n > 3999)
        return Results.BadRequest(new { error = "n must be between 1 and 3999" });

    string Romanize(int value)
    {
        int[] vals =    {1000,900,500,400,100, 90, 50, 40, 10,  9,  5,  4,  1};
        string[] syms = {"M", "CM","D", "CD","C","XC","L","XL","X","IX","V","IV","I"};

        var result = new System.Text.StringBuilder();
        for (int i = 0; i < vals.Length; i++)
        {
            while (value >= vals[i])
            {
                value -= vals[i];
                result.Append(syms[i]);
            }
        }
        return result.ToString();
    }

    var roman = Romanize(n);
    return Results.Ok(new { input = n, roman });
});

app.Run();