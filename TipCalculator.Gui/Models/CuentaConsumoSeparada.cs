using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipCalculator.Gui.Models
{
    public class CuentaConsumoSeparada
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public CuentaConsumo Cuenta { get; set; }

    }
}
