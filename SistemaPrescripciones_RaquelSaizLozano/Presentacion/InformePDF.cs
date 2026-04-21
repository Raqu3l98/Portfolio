using Presentacion;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Data;
using System.Drawing.Text;

namespace Prescripciones_RaquelSaiz
{
    internal class InformePDF : IDocument
    {
        // DataTable que contiene los datos que se mostrarán en el PDF
        private DataTable datos;

        public InformePDF(DataTable datos)
        {
            this.datos = datos;
        }
        // Define los metadatos del PDF (título, autor, etc.)
        // En este caso usa los valores por defecto de QuestPDF
        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        // Método donde se define toda la estructura y contenido del PDF
        // Este método es llamado automáticamente por QuestPDF al generar el documento
        public void Compose(IDocumentContainer container)
        {
            // Defino una página en el contenedor del documento
            container.Page(page =>
            {
                page.Margin(30);
                // Sección superior de la página con el título principal
                page.Header().Text("Informe de Residentes y Prescripciones").FontSize(16).Bold().AlignCenter();         
                page.Content().Table(table =>
                {
                    // Creo tantas columnas como tenga el DataTable
                    table.ColumnsDefinition(columns =>
                    {
                        foreach (DataColumn col in datos.Columns)
                            // RelativeColumn() hace que todas las columnas tengan el mismo ancho proporcional
                            columns.RelativeColumn();
                    });
                   
                    table.Header(header =>
                    {
                        // Recorro cada columna del DataTable
                        foreach (DataColumn col in datos.Columns)
                        {
                            //Creo una celda de encabezado
                            header.Cell().Background(Colores.colorPrincipalPDF).Padding(5).Text(col.ColumnName).Bold();
                        }
                    });
                    foreach (DataRow row in datos.Rows)
                    {
                        // Recorremos cada fila del DataTable
                        foreach (var item in row.ItemArray)
                        {
                            //Creo una celda para cada dato que tenga el DataTable
                            table.Cell().BorderBottom(1).BorderColor(Colores.colorSecundarioPDF).Padding(5).Text(item?.ToString() ?? "");
                        }
                    }
                });
                page.Footer().AlignCenter().Text(txt =>
                {
                    txt.Span("Generado el ").FontSize(10); txt.Span(DateTime.Now.ToString("dd/MM/yyyy")).FontSize(10).Bold();
                });
            });
        }
    }
}