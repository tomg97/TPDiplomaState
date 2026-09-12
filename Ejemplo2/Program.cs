using System;

namespace TPDiplomaState.Ejemplo2
{

    public interface IEstadoPedido {
        // Interfaz de estado. De esta clase se derivan los estados que implementan
        // el comportamiento del menú de despacho de pedidos. Cada estado tiene su propia lógica de transición y restricciones
        void Pagar(PedidoEcommerce pedido);
        void Despachar(PedidoEcommerce pedido);
        void Entregar(PedidoEcommerce pedido);
        void Cancelar(PedidoEcommerce pedido);
    }

    public class PedidoEcommerce {
        // Clase contexto. Representa el pedido de e-commerce y mantiene una referencia al estado actual
        // Además, conoce como cambiar de estado y delega el comportamiento a la clase de estado correspondiente
        private IEstadoPedido _estadoActual;

        public PedidoEcommerce() {
            _estadoActual = new EstadoPendientePago();
        }

        public void CambiarEstado(IEstadoPedido nuevo) => _estadoActual = nuevo;
        public IEstadoPedido EstadoActual => _estadoActual;

        public void Pagar() => _estadoActual.Pagar(this);
        public void Despachar() => _estadoActual.Despachar(this);
        public void Entregar() => _estadoActual.Entregar(this);
        public void Cancelar() => _estadoActual.Cancelar(this);
    }

    public class EstadoPendientePago : IEstadoPedido {
        // Implementación concreta de estado
        public void Pagar(PedidoEcommerce pedido) {
            Console.WriteLine("[INFO] Tarjeta de crédito validada. El pedido ha sido cobrado con éxito.");
            pedido.CambiarEstado(new EstadoPagado()); // Un estado concreto también puede cambiar a otro estado concreto
        }
        public void Despachar(PedidoEcommerce pedido) => Console.WriteLine("[RECHAZO] Las normativas evitan enviar pedidos faltos de impacto de pago.");
        public void Entregar(PedidoEcommerce pedido) => Console.WriteLine("[RECHAZO] No hay existencias que viajen en este instante para ser entregadas.");
        public void Cancelar(PedidoEcommerce pedido) {
            Console.WriteLine("[AVISO] El pedido se ha abortado limpiamente a petición formal ya que no registraba pago alguno.");
            pedido.CambiarEstado(new EstadoCancelado());
        }
    }

    public class EstadoPagado : IEstadoPedido {
        // Implementación concreta de estado
        public void Pagar(PedidoEcommerce pedido) => Console.WriteLine("[AVISO] El pedido ya cuenta con cobertura económica procesada desde antes.");
        public void Despachar(PedidoEcommerce pedido) {
            Console.WriteLine("[INFO] Embalando artículos. El pedido se entregó al correo. Ahora está EN VIAJE.");
            pedido.CambiarEstado(new EstadoEnviado()); // Un estado concreto también puede cambiar a otro estado concreto
        }
        public void Entregar(PedidoEcommerce pedido) => Console.WriteLine("[RECHAZO] Resulta imposible entregar un paquete pagado que todavía no asume el camión del correo p/ viaje.");
        public void Cancelar(PedidoEcommerce pedido) {
            Console.WriteLine("[INFO] Solicitando restitución y reintegro bancario al usuario. Se ha procedido a cancelar su paquete facturado.");
            pedido.CambiarEstado(new EstadoCancelado());
        }
    }

    public class EstadoEnviado : IEstadoPedido {
        // Implementación concreta de estado
        public void Pagar(PedidoEcommerce pedido) => Console.WriteLine("[RECHAZO] Este artículo va en la calle y ya registra cobro previo.");
        public void Despachar(PedidoEcommerce pedido) => Console.WriteLine("[RECHAZO] Actualmente este ítem cursa recorrido urbano. Fue despachado con anterioridad.");
        public void Entregar(PedidoEcommerce pedido) {
            Console.WriteLine("[ÉXITO] Firma del cliente registrada en puerta. El ciclo del pedido se considera CERRADO y ENTREGADO.");
            pedido.CambiarEstado(new EstadoPendientePago()); // Volvemos al estado inicial en este prototipo a fin del reset para el while/menú.
            Console.WriteLine("(La consola reseteó el pedido para permitir nuevas pruebas...)");
        }
        public void Cancelar(PedidoEcommerce pedido) => Console.WriteLine("[RECHAZO DESDE LOGÍSTICA] Lamentamos advertirle que artículos ingresados al vehículo carecen de retrocesos lógicos (Deberá tramitar una devolución posterior).");
    }

    public class EstadoCancelado : IEstadoPedido {
        // Implementación concreta de estado
        public void Pagar(PedidoEcommerce pedido) => Console.WriteLine("[AVISO] Una orden anuladada irrevocablemente no tiene la potestad de procesar tarjetas.");
        public void Despachar(PedidoEcommerce pedido) => Console.WriteLine("[AVISO] Las órdenes caídas frenan su ingreso a empaque.");
        public void Entregar(PedidoEcommerce pedido) => Console.WriteLine("[AVISO] La entrega sobre solicitudes truncadas es rechazada.");
        public void Cancelar(PedidoEcommerce pedido) => Console.WriteLine("[AVISO] Ya se encontraba anulado/cancelado con anterioridad.");
    }

    public class Program {
        // Cliente. Contiene el menú de interacción con el usuario y permite probar la máquina de estados
        // sin tener que modificar la lógica de los estados. El cliente no conoce la implementación concreta de los estados, solo la interfaz
        public static void Main(string[] args) {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE CARGO LOGÍSTICO Y PEDIDOS ===");
            PedidoEcommerce miPedido = new PedidoEcommerce();
            bool salir = false;

            while (!salir) {
                Console.WriteLine($"\n[ETAPA DETECTADA: {miPedido.EstadoActual.GetType().Name}]");
                Console.WriteLine("1. Abonar saldo para autorizar");
                Console.WriteLine("2. Desplegar caja en empaque para viaje");
                Console.WriteLine("3. Arribar a domicilio del comparador y rendir comprobante");
                Console.WriteLine("4. Frenar solicitud y anular/cancelar");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione etapa de transición: ");

                string menu = Console.ReadLine();
                Console.WriteLine();
                switch (menu) {
                    case "1": miPedido.Pagar(); break;
                    case "2": miPedido.Despachar(); break;
                    case "3": miPedido.Entregar(); break;
                    case "4": miPedido.Cancelar(); break;
                    case "5": salir = true; break;
                    default: Console.WriteLine("[ERROR] Opción equivocada."); break;
                }
            }
        }
    }
}