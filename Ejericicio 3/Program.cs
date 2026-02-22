// sistema de facturación con control antifraude

Console.WriteLine("Calculo total de una factura");
Console.WriteLine("Tipo de cliente: 1 Estudiante, 2 Docente, 3 Administrativo, 4 Externo");
int cliente = int.Parse(Console.ReadLine());
Console.WriteLine("Monto base");
double montobase = double.Parse(Console.ReadLine());
Console.WriteLine("Método de pago: 1 Efectivo, 2 tarjeta, 3 Transferencia");
int mododdepago = int.Parse(Console.ReadLine());
Console.WriteLine("Tiene cupón (s/n)");
string tienecupon = Console.ReadLine();

string codigocupon= "0";
if (tienecupon == "s")
{
    Console.WriteLine("ngrese su código");
    codigocupon = Console.ReadLine();
}

Console.WriteLine("Reporte antifraude: 1 Ninguno, 2 Cupón inválido repetido, 3 Pagos rechazados multiples");
int reportefraude = int.Parse(Console.ReadLine());
double porcentajedescuento = 0;
double recargo = 0;
double descuentocupon = 0;

switch (cliente)
{
    case 1:
        if (mododdepago == 1)
        {
            porcentajedescuento = 0.10;
        }
        else if (mododdepago == 2)
        {
            porcentajedescuento = 0.07;
        }
        break;
    case 2:
        if (mododdepago == 1)
        {
            porcentajedescuento = 0.05;
        }
        else if (mododdepago == 3)
        {
            porcentajedescuento = 0.08;
        }
        break;
    case 3:
        porcentajedescuento = 0.03;
        break;
    case 4:
        if (mododdepago == 1)
        {
            porcentajedescuento = 0.06;
        }
        else if(mododdepago == 2)
        {
            porcentajedescuento = 0.04;
        }
        else if (mododdepago == 3)
        {
            porcentajedescuento = 0.02;
        }
        break;
}

if (tienecupon == "s")
{
    string primeraletra = Console.ReadLine();
    int ultimonumero = int.Parse(Console.ReadLine());
    if (primeraletra == "u")
    {
        if (ultimonumero == 0 || ultimonumero == 2 || ultimonumero == 4 || ultimonumero == 6 || ultimonumero == 8)
        {
            descuentocupon = 0.05;
        }
    }
}

if (reportefraude > 1)
{
    if (reportefraude == 2)
    {
        porcentajedescuento = 0;
        descuentocupon = 0;
        recargo = montobase * 0.05;
    }
    if (reportefraude == 3)
    {
        porcentajedescuento = 0;
        descuentocupon = 0;
        recargo = montobase * 0.15;
    }
}

double montodescuento = (montobase * porcentajedescuento) + descuentocupon;
double  montofinal = montobase - montodescuento + recargo;
