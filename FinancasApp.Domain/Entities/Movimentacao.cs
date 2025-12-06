using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinancasApp.Domain.Enums;

namespace FinancasApp.Domain.Entities
{
    /// <summary>
    /// Modelo de entidade para Movimentação
    /// </summary>
    public class Movimentacao
    {
        public Guid? Id { get; set; }
        public string? Nome { get; set; }
        public DateTime? Data { get; set; }
        public decimal? Valor { get; set; }
        public TipoMovimentacao? Tipo { get; set; }
        public Guid? CategoriaId { get; set; }

        #region Relacionamentos
        public Categoria? Categoria { get; set; }

        #endregion
    }
}
