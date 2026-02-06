using ApVendas.Data;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ApVendas.Controllers
{
    public class RelatoriosController : Controller
    {
        private readonly AppDbContext _context;

        public RelatoriosController(AppDbContext context)
        {
            _context = context;
        }

        // Tela de filtros
        public IActionResult Index()
        {
            ViewBag.Clientes = new SelectList(_context.Clientes.ToList(), "Id", "Nome");
            return View();
        }

        // Exportar Excel (ABC)
        [HttpPost]
        public IActionResult ExportarExcel(int? clienteId, DateTime? dataDe, DateTime? dataAte)
        {
            var query = _context.Vendas
                .Include(v => v.Cliente)
                .AsQueryable();

            if (clienteId.HasValue)
                query = query.Where(v => v.ClienteId == clienteId.Value);

            if (dataDe.HasValue)
                query = query.Where(v => v.DataVenda >= dataDe.Value);

            if (dataAte.HasValue)
                query = query.Where(v => v.DataVenda <= dataAte.Value);

            var vendas = query.ToList();

            var totalGeral = vendas.Sum(v => v.Valor);
            var totalVendas = vendas.Count;

            var ticketMedio = totalVendas == 0 ? 0 : totalGeral / totalVendas;

            // Agrupamento por cliente (mais correto)
            var porCliente = vendas
                .GroupBy(v => new { v.ClienteId, v.Cliente.Nome })
                .Select(g => new
                {
                    ClienteId = g.Key.ClienteId,
                    Cliente = g.Key.Nome,
                    Total = g.Sum(x => x.Valor),
                    Quantidade = g.Count(),
                    TicketMedio = g.Sum(x => x.Valor) / g.Count()
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            // Curva ABC
            decimal acumulado = 0;

            var resultadoABC = porCliente.Select(x =>
            {
                var percentual = totalGeral == 0 ? 0 : (x.Total / totalGeral) * 100;
                acumulado += percentual;

                string classe;
                if (acumulado <= 80)
                    classe = "A";
                else if (acumulado <= 95)
                    classe = "B";
                else
                    classe = "C";

                return new
                {
                    x.Cliente,
                    x.Total,
                    Percentual = percentual,
                    PercentualAcumulado = acumulado,
                    Classe = classe
                };
            }).ToList();

            // Nome do cliente selecionado (para o cabeçalho)
            string nomeCliente = "Todos";
            if (clienteId.HasValue)
                nomeCliente = _context.Clientes.Find(clienteId.Value)?.Nome ?? "Não encontrado";

            string periodo = $"{(dataDe.HasValue ? dataDe.Value.ToShortDateString() : "Início")} até {(dataAte.HasValue ? dataAte.Value.ToShortDateString() : "Hoje")}";

            using var workbook = new XLWorkbook();

            // ============================
            // ABA 1 - RESUMO
            // ============================
            var wsResumo = workbook.Worksheets.Add("Resumo");
            int linha = 1;

            wsResumo.Cell(linha, 1).Value = "Relatório de Vendas";
            wsResumo.Range(linha, 1, linha, 4).Merge().Style.Font.SetBold().Font.FontSize = 16;
            linha += 2;

            wsResumo.Cell(linha, 1).Value = "Filtros:";
            wsResumo.Cell(linha, 2).Value = $"Cliente: {nomeCliente}";
            linha++;

            wsResumo.Cell(linha, 2).Value = $"Período: {periodo}";
            linha += 2;

            wsResumo.Cell(linha, 1).Value = "Total vendido:";
            wsResumo.Cell(linha, 2).Value = totalGeral;
            linha++;

            wsResumo.Cell(linha, 1).Value = "Quantidade de vendas:";
            wsResumo.Cell(linha, 2).Value = totalVendas;
            linha++;

            wsResumo.Cell(linha, 1).Value = "Ticket médio:";
            wsResumo.Cell(linha, 2).Value = ticketMedio;
            linha += 2;

            wsResumo.Cell(linha, 1).Value = $"Exportado em: {DateTime.Now:dd/MM/yyyy HH:mm}";
            wsResumo.Range(linha, 1, linha, 4).Merge().Style.Font.SetItalic();

            wsResumo.Columns().AdjustToContents();

            // ============================
            // ABA 2 - CURVA ABC
            // ============================
            var wsABC = workbook.Worksheets.Add("Curva ABC");
            linha = 1;

            wsABC.Cell(linha, 1).Value = "Curva ABC - Clientes";
            wsABC.Range(linha, 1, linha, 5).Merge().Style.Font.SetBold().Font.FontSize = 16;
            linha += 2;

            wsABC.Cell(linha, 1).Value = "Filtros:";
            wsABC.Cell(linha, 2).Value = $"Cliente: {nomeCliente}";
            linha++;

            wsABC.Cell(linha, 2).Value = $"Período: {periodo}";
            linha += 2;

            wsABC.Cell(linha, 1).Value = "Cliente";
            wsABC.Cell(linha, 2).Value = "Total Vendido";
            wsABC.Cell(linha, 3).Value = "% do Total";
            wsABC.Cell(linha, 4).Value = "% Acumulado";
            wsABC.Cell(linha, 5).Value = "Classe";
            wsABC.Range(linha, 1, linha, 5).Style.Font.SetBold();
            linha++;

            foreach (var item in resultadoABC)
            {
                wsABC.Cell(linha, 1).Value = item.Cliente;
                wsABC.Cell(linha, 2).Value = item.Total;
                wsABC.Cell(linha, 3).Value = item.Percentual;
                wsABC.Cell(linha, 4).Value = item.PercentualAcumulado;
                wsABC.Cell(linha, 5).Value = item.Classe;
                linha++;
            }

            wsABC.Columns().AdjustToContents();

            // ============================
            // ABA 3 - RANKING CLIENTES
            // ============================
            var wsRanking = workbook.Worksheets.Add("Ranking Clientes");
            linha = 1;

            wsRanking.Cell(linha, 1).Value = "Ranking de Clientes";
            wsRanking.Range(linha, 1, linha, 4).Merge().Style.Font.SetBold().Font.FontSize = 16;
            linha += 2;

            wsRanking.Cell(linha, 1).Value = "Cliente";
            wsRanking.Cell(linha, 2).Value = "Total Vendido";
            wsRanking.Cell(linha, 3).Value = "Qtd Vendas";
            wsRanking.Cell(linha, 4).Value = "Ticket Médio";
            wsRanking.Range(linha, 1, linha, 4).Style.Font.SetBold();
            linha++;

            foreach (var c in porCliente)
            {
                wsRanking.Cell(linha, 1).Value = c.Cliente;
                wsRanking.Cell(linha, 2).Value = c.Total;
                wsRanking.Cell(linha, 3).Value = c.Quantidade;
                wsRanking.Cell(linha, 4).Value = c.TicketMedio;
                linha++;
            }

            wsRanking.Columns().AdjustToContents();

            // ============================
            // ABA 4 - DETALHADO (VENDAS)
            // ============================
            var wsDetalhado = workbook.Worksheets.Add("Vendas Detalhadas");
            linha = 1;

            wsDetalhado.Cell(linha, 1).Value = "Relatório Detalhado de Vendas";
            wsDetalhado.Range(linha, 1, linha, 4).Merge().Style.Font.SetBold().Font.FontSize = 16;
            linha += 2;

            wsDetalhado.Cell(linha, 1).Value = "Cliente";
            wsDetalhado.Cell(linha, 2).Value = "Valor";
            wsDetalhado.Cell(linha, 3).Value = "Data";
            wsDetalhado.Cell(linha, 4).Value = "ID Venda";
            wsDetalhado.Range(linha, 1, linha, 4).Style.Font.SetBold();
            linha++;

            foreach (var v in vendas.OrderBy(v => v.DataVenda))
            {
                wsDetalhado.Cell(linha, 1).Value = v.Cliente?.Nome ?? "Sem cliente";
                wsDetalhado.Cell(linha, 2).Value = v.Valor;
                wsDetalhado.Cell(linha, 3).Value = v.DataVenda.ToShortDateString();
                wsDetalhado.Cell(linha, 4).Value = v.Id.ToString();
                linha++;
            }

            wsDetalhado.Columns().AdjustToContents();

            // Exportar
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "RelatorioVendas.xlsx");
        }

    }
}
