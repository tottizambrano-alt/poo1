using System;

namespace SistemaBancario
{
   
    public class Cliente
    {
        // Atributos (Campos privados)
        private string nombre;
        private double monto;

        // Método: Constructor
        public Cliente(string nombre)
        {
            this.nombre = nombre;
            this.monto = 0; // Todo cliente inicia con 0 pesos/dólares
        }

        // Método: Depositar
        public void Depositar(double monto)
        {
            this.monto += monto;
        }

        // Método: Extraer
        public void Extraer(double monto)
        {
            if (monto <= this.monto)
            {
                this.monto -= monto;
            }
            else
            {
                Console.WriteLine($"[Error] {nombre} no tiene suficientes fondos para extraer ${monto}.");
            }
        }

        // Método: RetornarMonto
        public double RetornarMonto()
        {
            return this.monto;
        }

        // Método auxiliar para mostrar los datos del cliente (Opcional)
        public void Imprimir()
        {
            Console.WriteLine($"{nombre} tiene depositado: ${monto}");
        }
    }

    public class Banco
    {
        // Atributos: 3 objetos de la clase Cliente
        private Cliente cliente1;
        private Cliente cliente2;
        private Cliente cliente3;

        // Método: Constructor
        public Banco()
        {
            // Se instancian los 3 clientes fijos requeridos
            cliente1 = new Cliente("Juan");
            cliente2 = new Cliente("Ana");
            cliente3 = new Cliente("Pedro");
        }

        // Método: Operar (Simula depósitos y extracciones en el día)
        public void Operar()
        {
            Console.WriteLine("--- Iniciando operaciones del día ---");

            cliente1.Depositar(500);
            cliente2.Depositar(1000);
            cliente3.Depositar(200);

            // Juan hace una extracción válida
            cliente1.Extraer(150);

            // Pedro intenta sacar más de lo que tiene
            cliente3.Extraer(300);

        }

        // Método: DepositosTotales
        public void DepositosTotales()
        {
            // Mostramos primero el saldo individual de cada uno
            cliente1.Imprimir();
            cliente2.Imprimir();
            cliente3.Imprimir();

            double total = cliente1.RetornarMonto() +
                           cliente2.RetornarMonto() +
                           cliente3.RetornarMonto();

            Console.WriteLine($"CANTIDAD TOTAL EN EL BANCO: ${total}");
 
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
         
            Banco banco = new Banco();

           
            banco.Operar();

           
            banco.DepositosTotales();

           
            Console.ReadLine();
        }
    }
}