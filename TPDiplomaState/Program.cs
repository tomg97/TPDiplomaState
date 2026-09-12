using System;

namespace TPDiplomaState {
    
    public interface IEstadoMaquina {
        // Interfaz de estado. De esta clase se derivan los estados que implementan
        // el comportamiento de la máquina expendedora según el estado pasado en la firma
        void InsertarDinero(MaquinaExpendedora maquina);
        void RetirarDinero(MaquinaExpendedora maquina);
        void EmitirProducto(MaquinaExpendedora maquina);
    }

    public class MaquinaExpendedora {
        // Clase contexto. Representa la máquina expendedora y mantiene una referencia al estado actual
        // Además, conoce como cambiar de estado y delega el comportamiento a la clase de estado correspondiente
        public int Stock { get; set; }
        private IEstadoMaquina _estadoActual;

        public MaquinaExpendedora(int stockInicial) {
            Stock = stockInicial;
            if (Stock > 0)
                _estadoActual = new EstadoSinDinero();
            else
                _estadoActual = new EstadoSinStock();
        }

        public void CambiarEstado(IEstadoMaquina nuevo) => _estadoActual = nuevo;
        public IEstadoMaquina EstadoActual => _estadoActual;

        public void InsertarDinero() => _estadoActual.InsertarDinero(this);
        public void RetirarDinero() => _estadoActual.RetirarDinero(this);
        public void EmitirProducto() => _estadoActual.EmitirProducto(this);
    }

    public class EstadoSinDinero : IEstadoMaquina {
        // Implementación concreta de estado
        public void InsertarDinero(MaquinaExpendedora maquina) {
            Console.WriteLine("Dinero ingresado exitosamente.");
            maquina.CambiarEstado(new EstadoConDinero()); // Un estado concreto también puede cambiar a otro estado concreto
        }
        public void RetirarDinero(MaquinaExpendedora maquina) => Console.WriteLine("No se puede devolver importe. No hay dinero ingresado.");
        public void EmitirProducto(MaquinaExpendedora maquina) => Console.WriteLine("Por favor ingrese dinero primero.");
    }

    public class EstadoConDinero : IEstadoMaquina {
        // Implementación concreta de estado
        public void InsertarDinero(MaquinaExpendedora maquina) => Console.WriteLine("Ya hay dinero ingresado, por favor emita un producto.");
        public void RetirarDinero(MaquinaExpendedora maquina) {
            Console.WriteLine("Devolviendo las monedas... (Mecanismo de expulsión)");
            maquina.CambiarEstado(new EstadoSinDinero());
        }
        public void EmitirProducto(MaquinaExpendedora maquina) {
            Console.WriteLine("¡Bip bip!... Entregando producto por la bandeja.");
            maquina.Stock--;

            if (maquina.Stock > 0)
                maquina.CambiarEstado(new EstadoSinDinero()); // Un estado concreto también puede cambiar a otro estado concreto
            else
                maquina.CambiarEstado(new EstadoSinStock());
        }
    }

    public class EstadoSinStock : IEstadoMaquina {
        // Implementación concreta de estado
        public void InsertarDinero(MaquinaExpendedora maquina) => Console.WriteLine("Máquina vacía. Le rechazamos la moneda.");
        public void RetirarDinero(MaquinaExpendedora maquina) => Console.WriteLine("No se ingresó dinero.");
        public void EmitirProducto(MaquinaExpendedora maquina) => Console.WriteLine("No quedan productos...");
    }

    public class Program {
        // Cliente. Interactúa con la máquina expendedora a través de la interfaz de estado
        // sin conocer los detalles de implementación de cada estado.
        public static void Main(string[] args) {
            Console.Clear();
            Console.WriteLine("=== MÁQUINA DE CAFÉ (Ejemplo 1) ===");
            Console.Write("Ingrese la cantidad de stock inicial (ej. 3): ");
            int stock = 0;
            while (!int.TryParse(Console.ReadLine(), out stock) || stock < 0) {
                Console.Write("Ingrese un número válido mayor o igual a 0: ");
            }

            MaquinaExpendedora maquina = new MaquinaExpendedora(stock);
            bool salir = false;

            while (!salir) {
                Console.WriteLine($"\n[Stock Real: {maquina.Stock}] - [Estado Sensor: {maquina.EstadoActual.GetType().Name}]");
                Console.WriteLine("1. Insertar moneda");
                Console.WriteLine("2. Cancelar y retirar dinero");
                Console.WriteLine("3. Presionar botón para emitir producto");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione acción en la botonera: ");

                string menu = Console.ReadLine();
                switch (menu) {
                    case "1": maquina.InsertarDinero(); break;
                    case "2": maquina.RetirarDinero(); break;
                    case "3": maquina.EmitirProducto(); break;
                    case "4": salir = true; break;
                    default: Console.WriteLine("Botón inesperado en la máquina."); break;
                }
            }
        }
    }
}