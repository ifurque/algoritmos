using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Collections;
using System.Windows.Forms;


namespace WindowsFormsApplication24
{
    public class Cafetera
    {
        public int _capacidadMaxima;
        public int _cantidadActual;
        public ProgressBar pbCafetera { set; get;}

        public Cafetera()
        {
            _capacidadMaxima = 1000;
            _cantidadActual = 0;
        }

        public Cafetera(int capacidadMaxima)
        {
            _capacidadMaxima = capacidadMaxima;
            _cantidadActual = capacidadMaxima;
        }

        public Cafetera(int capacidadMaxima, int cantidadActual)
        {
            _capacidadMaxima = capacidadMaxima;

            if (cantidadActual > capacidadMaxima)
            {
                _cantidadActual = capacidadMaxima;
            }
            else
            {
                _cantidadActual = cantidadActual;
            }
        }

        public int CapacidadMaxima
        {
            get { return _capacidadMaxima; }
            set { _capacidadMaxima = value; }
        }

        public int CantidadActual
        {
            get { return _cantidadActual; }
            set
            {
                if (value > _capacidadMaxima)
                {
                    _cantidadActual = _capacidadMaxima;
                }
                else
                {
                    _cantidadActual = value;
                }
            }
        }

        public void LlenarCafetera()
        {
            _cantidadActual = _capacidadMaxima;
        }

        public void ServirTaza(int capacidadTaza)
        {
            int aServir;

            if (capacidadTaza > 200)
            {
                aServir = 200;
            }
            else
            {
                aServir = capacidadTaza;
            }

            if (_cantidadActual >= aServir)
            {
                _cantidadActual -= aServir;
                Console.WriteLine("Se sirvieron " + aServir + " c.c. en la taza.");
            }
            else
            {
                Console.WriteLine("Solo quedaban " + _cantidadActual + " c.c. Se sirvió eso.");
                _cantidadActual = 0;
            }
        }

        public void AgregarCafe(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("Error: No se puede agregar una cantidad negativa o nula de café.");
                return;
            }

            _cantidadActual += cantidad;

            if (_cantidadActual > _capacidadMaxima)
            {
                _cantidadActual = _capacidadMaxima;
            }
        }
        public void crearProgressBar(int orden)
        {
            this.pbCafetera = new ProgressBar();
            this.pbCafetera.Location = new System.Drawing.Point(159,164+orden);
            this.pbCafetera.Name = "pbCafetera" + ToString();
            this.pbCafetera.Size = new System.Drawing.Size(400,54);
            this.pbCafetera.TabIndex = orden + 15;
        }

        public void PreguntarAlCliente()
        {
            Console.WriteLine("[Café disponible: " + _cantidadActual + " c.c.]");
            Console.WriteLine("¿Cuánto café desea en su taza? (Máximo 200 c.c.)");

            int deseado;

            if (int.TryParse(Console.ReadLine(), out deseado))
            {
                ServirTaza(deseado);
            }
            else
            {
                Console.WriteLine("Entrada no válida. Ingrese un número.");
            }

            Console.WriteLine("-------------------------------------------");
        }
    }
}
