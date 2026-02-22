// sistema de facturación con control antifraude

Console.WriteLine("Calculo total de una factura");
Console.WriteLine("Tipo de cliente: 1 Estudiante, 2 Docente, 3 Administrativo, 4 Externo");
int estudiante = int.Parse(Console.ReadLine());
int docente = int.Parse(Console.ReadLine());
int admin = int.Parse(Console.ReadLine());
int externo = int.Parse(Console.ReadLine());
Console.WriteLine("Monto base");
double montobase = double.Parse(Console.ReadLine());
Console.WriteLine("Método de pago: 1 Efectivo, 2 tarjeta, 3 Transferencia");
double efectivo = double.Parse(Console.ReadLine());
double tarjeta = double.Parse(Console.ReadLine());
double transferencia = double.Parse(Console.ReadLine());
Console.WriteLine("Tiene cupón (s/n)");
string tienecupon = Console.ReadLine();

string codigocupon= "0";
if (tienecupon == "s")
{
    Console.WriteLine("ngrese su código");
    codigocupon = Console.ReadLine();
}

Console.WriteLine("Reporte antifraude: 1 Ninguno, 2 Cupón inválido repetido, 3 Pagos rechazados multiples");
int ninguno = int.Parse(Console.ReadLine());
int cuponinvalido = int.Parse(Console.ReadLine());
int rehcazopago = int.Parse(Console.ReadLine());

double descuento = 0;
double recargo = 0;
double descuentocupon = 0;

