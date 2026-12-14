Imports System.Drawing.Imaging
Imports System.IO
Imports QuestPDF.Fluent
Imports QuestPDF.Helpers
Imports QuestPDF.Infrastructure

''' <summary>
''' Servicio de generación de documentos PDF institucionales con QuestPDF.
''' Genera diseños específicos por tipo de reporte, con encabezado repetido, paginación y totales.
''' </summary>
Public NotInheritable Class PdfExportService

    Private Sub New()
    End Sub

    Private Shared _logoBytes As Byte() = Nothing

    Shared Sub New()
        QuestPDF.Settings.License = LicenseType.Community
    End Sub

    Private Shared Function ObtenerLogoBytes() As Byte()
        If _logoBytes IsNot Nothing Then Return _logoBytes
        Try
            Dim img As System.Drawing.Image = My.Resources.Resources.Emblema_de_escudo_con_libro_y_laureles
            If img IsNot Nothing Then
                Using ms As New MemoryStream()
                    img.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                    _logoBytes = ms.ToArray()
                End Using
            End If
        Catch
            _logoBytes = Array.Empty(Of Byte)()
        End Try
        Return _logoBytes
    End Function

    Public Shared Function SugerirNombreArchivo(tipoReporte As String) As String
        Dim slug As String = tipoReporte.Trim() _
            .Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u") _
            .Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U") _
            .Replace(" ", "_")
        Return $"Reporte_{slug}_{DateTime.Now:yyyy-MM-dd}.pdf"
    End Function

    Public Shared Sub ExportarReporte(rutaArchivo As String, resultado As ResultadoReporte, filtro As FiltroReporte)
        If resultado Is Nothing Then Throw New ArgumentNullException(NameOf(resultado))
        If String.IsNullOrWhiteSpace(rutaArchivo) Then Throw New ArgumentException("Ruta de archivo PDF inválida.")

        Dim usuarioActual As String = If(String.IsNullOrWhiteSpace(SesionService.UsuarioActual), "Sistema", $"{SesionService.UsuarioActual} ({SesionService.RolActual})")
        Dim fechaGen As String = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")

        If resultado.EsDetalleEstudiante Then
            ExportarEstudiantesDetallado(rutaArchivo, resultado, filtro, usuarioActual, fechaGen)
            Return
        End If

        ExportarTablaEstandar(rutaArchivo, resultado, filtro, usuarioActual, fechaGen)
    End Sub

    Private Shared Sub ComponerEncabezado(header As IContainer, titulo As String, subtitulo As String, filtrosTxt As String, usuario As String, fechaGen As String)
        Dim azulOscuro As String = "#0B3C78"
        Dim azulSuave As String = "#EAF4FC"
        Dim grisBorde As String = "#D6E2EE"
        Dim logo As Byte() = ObtenerLogoBytes()

        header.PaddingBottom(8).Column(Sub(col)
                                          col.Item().Background(azulOscuro).Padding(10).Row(Sub(row)
                                                                                                If logo IsNot Nothing AndAlso logo.Length > 0 Then
                                                                                                    row.ConstantItem(46).Height(46).Image(logo).FitArea()
                                                                                                End If
                                                                                                row.RelativeItem().PaddingLeft(10).Column(Sub(c)
                                                                                                                                             c.Item().Text("SISTEMA ACADÉMICO").FontSize(13).Bold().FontColor(Colors.White)
                                                                                                                                             c.Item().Text("Gestión, conocimiento, mejores futuros").FontSize(8.5F).FontColor("#BEDEFA")
                                                                                                                                             c.Item().PaddingTop(2).Text(titulo).FontSize(11).Bold().FontColor(Colors.White)
                                                                                                                                         End Sub)
                                                                                                row.ConstantItem(180).AlignRight().Column(Sub(c)
                                                                                                                                              c.Item().AlignRight().Text("EDUCACIÓN | DISCIPLINA | PROGRESO").FontSize(7.5F).Bold().FontColor("#BEDEFA")
                                                                                                                                              c.Item().AlignRight().PaddingTop(3).Text($"Generado: {fechaGen}").FontSize(8).FontColor(Colors.White)
                                                                                                                                              c.Item().AlignRight().Text($"Usuario: {usuario}").FontSize(8).FontColor(Colors.White)
                                                                                                                                          End Sub)
                                                                                            End Sub)

                                          col.Item().Background(azulSuave).Border(0.5F).BorderColor(grisBorde).PaddingHorizontal(8).PaddingVertical(5).Row(Sub(r)
                                                                                                                                                               r.RelativeItem().Text($"Filtros aplicados: {filtrosTxt}").FontSize(8).FontColor("#16324F")
                                                                                                                                                               If Not String.IsNullOrWhiteSpace(subtitulo) Then
                                                                                                                                                                   r.ConstantItem(280).AlignRight().Text(subtitulo).FontSize(8).Italic().FontColor("#3B5978")
                                                                                                                                                               End If
                                                                                                                                                           End Sub)
                                      End Sub)
    End Sub

    Private Shared Sub ComponerPiePagina(footer As IContainer)
        footer.BorderTop(0.5F).BorderColor("#D6E2EE").PaddingTop(4).Row(Sub(row)
                                                                            row.RelativeItem().Text("Sistema de Gestión Académica — Documento oficial generado desde BDUniversidad.accdb").FontSize(8).FontColor("#66788A")
                                                                            row.ConstantItem(120).AlignRight().Text(Sub(t)
                                                                                                                        t.DefaultTextStyle(Function(s) s.FontSize(8).FontColor("#0B3C78").SemiBold())
                                                                                                                        t.Span("Página ")
                                                                                                                        t.CurrentPageNumber()
                                                                                                                        t.Span(" de ")
                                                                                                                        t.TotalPages()
                                                                                                                    End Sub)
                                                                        End Sub)
    End Sub

    Private Shared Sub ExportarTablaEstandar(rutaArchivo As String, resultado As ResultadoReporte, filtro As FiltroReporte, usuario As String, fechaGen As String)
        Dim dt As DataTable = resultado.TablaPrincipal
        Dim columnasVisibles As New List(Of DataColumn)()
        For Each col As DataColumn In dt.Columns
            If Not String.Equals(col.ColumnName, "IdEstudiante", StringComparison.OrdinalIgnoreCase) Then
                columnasVisibles.Add(col)
            End If
        Next

        Dim usarHorizontal As Boolean = columnasVisibles.Count >= 7

        Document.Create(Sub(container)
                            container.Page(Sub(page)
                                               page.Size(If(usarHorizontal, PageSizes.A4.Landscape(), PageSizes.A4))
                                               page.Margin(22)
                                               page.DefaultTextStyle(Function(x) x.FontSize(8.2F).FontFamily("Lato").FontColor("#16324F"))

                                               page.Header().Element(Sub(h) ComponerEncabezado(h, resultado.TituloReporte, resultado.SubtituloReporte, filtro.DescripcionFiltros, usuario, fechaGen))

                                               page.Content().Column(Sub(col)
                                                                         If dt.Rows.Count = 0 Then
                                                                             col.Item().Padding(20).AlignCenter().Text("No existen registros para los filtros seleccionados.").FontSize(10).Italic()
                                                                             Return
                                                                         End If

                                                                         col.Item().Table(Sub(table)
                                                                                              table.ColumnsDefinition(Sub(cols)
                                                                                                                          For Each dc As DataColumn In columnasVisibles
                                                                                                                              Dim peso As Single = ObtenerPesoColumna(dc.ColumnName)
                                                                                                                              cols.RelativeColumn(peso)
                                                                                                                          Next
                                                                                                                      End Sub)

                                                                                              table.Header(Sub(header)
                                                                                                               For Each dc As DataColumn In columnasVisibles
                                                                                                                   header.Cell().Background("#125FA8").Border(0.5F).BorderColor("#0B3C78").PaddingVertical(5).PaddingHorizontal(4).Text(FormatearNombreColumna(dc.ColumnName)).FontSize(8.2F).Bold().FontColor(Colors.White)
                                                                                                               Next
                                                                                                           End Sub)

                                                                                              For i As Integer = 0 To dt.Rows.Count - 1
                                                                                                  Dim fila As DataRow = dt.Rows(i)
                                                                                                  Dim bg As String = If(i Mod 2 = 0, "#FFFFFF", "#F5FAFE")
                                                                                                  For Each dc As DataColumn In columnasVisibles
                                                                                                      Dim texto As String = FormatearValorCelda(dc, fila(dc))
                                                                                                      Dim cell = table.Cell().Background(bg).Border(0.4F).BorderColor("#D6E2EE").PaddingVertical(4).PaddingHorizontal(4)
                                                                                                      If EsColumnaNumerica(dc) Then
                                                                                                          cell.AlignRight().Text(texto).FontSize(8.0F)
                                                                                                      Else
                                                                                                          cell.Text(texto).FontSize(8.0F)
                                                                                                      End If
                                                                                                  Next
                                                                                              Next
                                                                                          End Sub)

                                                                         ' Totales y subtotales
                                                                         col.Item().PaddingTop(10).Background("#EAF4FC").Border(0.8F).BorderColor("#125FA8").Padding(8).Row(Sub(r)
                                                                                                                                                                                r.RelativeItem().Text($"Total de registros exportados: {resultado.TotalRegistros}").FontSize(9).Bold().FontColor("#0B3C78")
                                                                                                                                                                                If resultado.Subtotales.Count > 0 Then
                                                                                                                                                                                    Dim listaSub As New List(Of String)()
                                                                                                                                                                                    For Each kv In resultado.Subtotales
                                                                                                                                                                                        listaSub.Add($"{kv.Key}: {kv.Value}")
                                                                                                                                                                                    Next
                                                                                                                                                                                    r.RelativeItem(2).AlignRight().Text(String.Join("   |   ", listaSub)).FontSize(8.8F).SemiBold().FontColor("#16324F")
                                                                                                                                                                                End If
                                                                                                                                                                            End Sub)
                                                                     End Sub)

                                               page.Footer().Element(Sub(f) ComponerPiePagina(f))
                                           End Sub)
                        End Sub).GeneratePdf(rutaArchivo)
    End Sub

    Private Shared Sub ExportarEstudiantesDetallado(rutaArchivo As String, resultado As ResultadoReporte, filtro As FiltroReporte, usuario As String, fechaGen As String)
        Document.Create(Sub(container)
                            container.Page(Sub(page)
                                               page.Size(PageSizes.A4)
                                               page.Margin(22)
                                               page.DefaultTextStyle(Function(x) x.FontSize(8.4F).FontFamily("Lato").FontColor("#16324F"))

                                               page.Header().Element(Sub(h) ComponerEncabezado(h, resultado.TituloReporte, resultado.SubtituloReporte, filtro.DescripcionFiltros, usuario, fechaGen))

                                               page.Content().Column(Sub(col)
                                                                         If resultado.FichasEstudiantes.Count = 0 Then
                                                                             col.Item().Padding(20).AlignCenter().Text("No existen estudiantes que coincidan con los filtros seleccionados.").FontSize(10).Italic()
                                                                             Return
                                                                         End If

                                                                         For idx As Integer = 0 To resultado.FichasEstudiantes.Count - 1
                                                                             Dim ficha As FichaEstudianteCompleta = resultado.FichasEstudiantes(idx)
                                                                             If idx > 0 Then
                                                                                 col.Item().PageBreak()
                                                                             End If

                                                                             ComponerFichaEstudiante(col, ficha)
                                                                         Next

                                                                         col.Item().PaddingTop(10).Background("#EAF4FC").Border(0.8F).BorderColor("#125FA8").Padding(8).Text(
                                                                             $"Resumen general de exportación: {resultado.FichasEstudiantes.Count} ficha(s) de estudiante procesada(s).   |   {resultado.ResumenTexto}"
                                                                         ).FontSize(8.8F).Bold().FontColor("#0B3C78")
                                                                     End Sub)

                                               page.Footer().Element(Sub(f) ComponerPiePagina(f))
                                           End Sub)
                        End Sub).GeneratePdf(rutaArchivo)
    End Sub

    Private Shared Sub ComponerFichaEstudiante(col As ColumnDescriptor, ficha As FichaEstudianteCompleta)
        ' 1. Cabecera y datos personales completos
        col.Item().Background("#0B3C78").Padding(7).Text(
            $"FICHA INTEGRAL DEL ESTUDIANTE: {ficha.NombreCompleto}  ({ficha.CodigoEstudiante})"
        ).FontSize(10).Bold().FontColor(Colors.White)

        col.Item().Border(0.6F).BorderColor("#D6E2EE").Background("#F5FAFE").Padding(8).Table(Sub(t)
                                                                                                  t.ColumnsDefinition(Sub(c)
                                                                                                                          c.RelativeColumn(1)
                                                                                                                          c.RelativeColumn(1)
                                                                                                                          c.RelativeColumn(1)
                                                                                                                      End Sub)
                                                                                                  t.Cell().Text($"Código: {ficha.CodigoEstudiante}").FontSize(8.3F)
                                                                                                  t.Cell().Text($"DNI: {ficha.DNI}").FontSize(8.3F)
                                                                                                  t.Cell().Text($"Estado: {ficha.Estado}").FontSize(8.3F).Bold()
                                                                                                  t.Cell().Text($"Carrera: {ficha.Carrera}").FontSize(8.3F)
                                                                                                  t.Cell().Text($"Fecha nac.: {ficha.FechaNacimiento}").FontSize(8.3F)
                                                                                                  t.Cell().Text($"Sexo: {ficha.Sexo}").FontSize(8.3F)
                                                                                                  t.Cell().Text($"Teléfono: {ficha.Telefono}").FontSize(8.3F)
                                                                                                  t.Cell().Text($"Correo: {ficha.Correo}").FontSize(8.3F)
                                                                                                  t.Cell().Text($"Fecha ingreso: {ficha.FechaIngreso}").FontSize(8.3F)
                                                                                                  t.Cell().ColumnSpan(2).Text($"Dirección: {ficha.Direccion}").FontSize(8.3F)
                                                                                                  t.Cell().Text($"Distrito: {ficha.Distrito}").FontSize(8.3F)
                                                                                              End Sub)

        ' 2. Matrículas
        col.Item().PaddingTop(8).Text("1. Historial de Matrículas").FontSize(9.2F).Bold().FontColor("#0B3C78")
        If ficha.Matriculas.Rows.Count = 0 Then
            col.Item().PaddingLeft(6).Text("No registra matrículas.").Italic().FontSize(8.2F)
        Else
            col.Item().Table(Sub(t)
                                 t.ColumnsDefinition(Sub(c)
                                                         c.RelativeColumn(0.8F)
                                                         c.RelativeColumn(1.2F)
                                                         c.RelativeColumn(1.1F)
                                                         c.RelativeColumn(1.0F)
                                                         c.RelativeColumn(1.0F)
                                                         c.RelativeColumn(1.0F)
                                                         c.RelativeColumn(1.0F)
                                                     End Sub)
                                 t.Header(Sub(h)
                                              For Each hdr As String In {"N° Mat.", "Periodo", "Fecha", "Estado", "Total (S/)", "Pagado (S/)", "Saldo (S/)"}
                                                  h.Cell().Background("#125FA8").Padding(4).Text(hdr).FontSize(8).Bold().FontColor(Colors.White)
                                              Next
                                          End Sub)
                                 For Each r As DataRow In ficha.Matriculas.Rows
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("IdMatricula").ToString())
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Periodo").ToString())
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(If(IsDBNull(r("FechaMatricula")), "--", Convert.ToDateTime(r("FechaMatricula")).ToString("dd/MM/yyyy")))
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Estado").ToString())
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).AlignRight().Text(Convert.ToDecimal(r("TotalPagar")).ToString("N2"))
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).AlignRight().Text(Convert.ToDecimal(r("TotalPagado")).ToString("N2"))
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).AlignRight().Text(Convert.ToDecimal(r("SaldoPendiente")).ToString("N2"))
                                 Next
                             End Sub)
        End If

        ' 3. Cursos, Docentes, Horarios y Calificaciones
        col.Item().PaddingTop(8).Text("2. Cursos Matriculados, Horarios y Calificaciones").FontSize(9.2F).Bold().FontColor("#0B3C78")
        If ficha.CursosNotas.Rows.Count = 0 Then
            col.Item().PaddingLeft(6).Text("No registra cursos matriculados.").Italic().FontSize(8.2F)
        Else
            col.Item().Table(Sub(t)
                                 t.ColumnsDefinition(Sub(c)
                                                         c.RelativeColumn(0.9F)
                                                         c.RelativeColumn(1.8F)
                                                         c.RelativeColumn(0.9F)
                                                         c.RelativeColumn(1.8F)
                                                         c.RelativeColumn(2.4F)
                                                         c.RelativeColumn(1.1F)
                                                     End Sub)
                                 t.Header(Sub(h)
                                              For Each hdr As String In {"Periodo", "Curso (Ciclo/Créd./Hrs)", "Docente", "Horario", "Evaluaciones", "Final / Estado"}
                                                  h.Cell().Background("#125FA8").Padding(4).Text(hdr).FontSize(7.8F).Bold().FontColor(Colors.White)
                                              Next
                                          End Sub)
                                 For Each r As DataRow In ficha.CursosNotas.Rows
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Periodo").ToString()).FontSize(7.8F)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text($"{r("CodigoCurso")} - {r("NombreCurso")} (Ciclo {r("Ciclo")}, {r("Creditos")} cr., {r("HorasSemanales")} h)").FontSize(7.8F)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Docente").ToString()).FontSize(7.8F)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Horario").ToString()).FontSize(7.8F)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Evaluaciones").ToString()).FontSize(7.8F)
                                     Dim nf As Double = If(IsDBNull(r("NotaFinal")), 0, Convert.ToDouble(r("NotaFinal")))
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text($"{nf:0.00} - {r("EstadoCurso")}").FontSize(7.8F).SemiBold()
                                 Next
                             End Sub)
        End If

        ' 4. Asistencias y Resumen
        col.Item().PaddingTop(8).Text(
            $"3. Asistencias (Presentes: {ficha.Presentes} | Tardanzas: {ficha.Tardanzas} | Faltas: {ficha.Faltas} | Justificados: {ficha.Justificados})"
        ).FontSize(9.2F).Bold().FontColor("#0B3C78")
        If ficha.Asistencias.Rows.Count = 0 Then
            col.Item().PaddingLeft(6).Text("No registra asistencias.").Italic().FontSize(8.2F)
        Else
            col.Item().Table(Sub(t)
                                 t.ColumnsDefinition(Sub(c)
                                                         c.RelativeColumn(1.0F)
                                                         c.RelativeColumn(2.2F)
                                                         c.RelativeColumn(1.0F)
                                                         c.RelativeColumn(1.1F)
                                                         c.RelativeColumn(2.2F)
                                                     End Sub)
                                 t.Header(Sub(h)
                                              For Each hdr As String In {"Periodo", "Curso", "Fecha", "Estado", "Observación"}
                                                  h.Cell().Background("#125FA8").Padding(4).Text(hdr).FontSize(8).Bold().FontColor(Colors.White)
                                              Next
                                          End Sub)
                                 For Each r As DataRow In ficha.Asistencias.Rows
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Periodo").ToString()).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Curso").ToString()).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(Convert.ToDateTime(r("Fecha")).ToString("dd/MM/yyyy")).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("EstadoAsistencia").ToString()).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Observacion").ToString()).FontSize(8)
                                 Next
                             End Sub)
        End If

        ' 5. Pagos
        col.Item().PaddingTop(8).Text(
            $"4. Historial de Pagos (Total facturado: S/ {ficha.TotalPagarAcumulado:N2} | Pagado: S/ {ficha.TotalPagadoAcumulado:N2} | Saldo pendiente: S/ {ficha.SaldoPendienteAcumulado:N2})"
        ).FontSize(9.2F).Bold().FontColor("#0B3C78")
        If ficha.Pagos.Rows.Count = 0 Then
            col.Item().PaddingLeft(6).Text("No registra pagos.").Italic().FontSize(8.2F)
        Else
            col.Item().Table(Sub(t)
                                 t.ColumnsDefinition(Sub(c)
                                                         c.RelativeColumn(0.8F)
                                                         c.RelativeColumn(1.1F)
                                                         c.RelativeColumn(1.6F)
                                                         c.RelativeColumn(1.0F)
                                                         c.RelativeColumn(1.1F)
                                                         c.RelativeColumn(1.2F)
                                                         c.RelativeColumn(1.0F)
                                                     End Sub)
                                 t.Header(Sub(h)
                                              For Each hdr As String In {"Matr.", "Periodo", "Concepto", "Fecha", "Método", "Operación", "Monto (S/)"}
                                                  h.Cell().Background("#125FA8").Padding(4).Text(hdr).FontSize(8).Bold().FontColor(Colors.White)
                                              Next
                                          End Sub)
                                 For Each r As DataRow In ficha.Pagos.Rows
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("IdMatricula").ToString()).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Periodo").ToString()).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("Concepto").ToString()).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(Convert.ToDateTime(r("FechaPago")).ToString("dd/MM/yyyy")).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("MetodoPago").ToString()).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).Text(r("NumeroOperacion").ToString()).FontSize(8)
                                     t.Cell().Border(0.4F).BorderColor("#D6E2EE").Padding(3).AlignRight().Text(Convert.ToDecimal(r("Monto")).ToString("N2")).FontSize(8)
                                 Next
                             End Sub)
        End If
    End Sub

    Public Shared Sub ExportarConstanciaMatricula(
        rutaArchivo As String,
        idMatricula As Integer,
        nombreEst As String,
        codigoEst As String,
        dniEst As String,
        carreraEst As String,
        periodoEst As String,
        estadoMat As String,
        fechaMat As DateTime,
        totalCreditos As Integer,
        totalPagar As Decimal,
        dtCursos As DataTable
    )
        Dim usuarioActual As String = If(String.IsNullOrWhiteSpace(SesionService.UsuarioActual), "Secretaría Académica", SesionService.UsuarioActual)
        Dim fechaGen As String = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")

        Document.Create(Sub(container)
                            container.Page(Sub(page)
                                               page.Size(PageSizes.A4)
                                               page.Margin(28)
                                               page.DefaultTextStyle(Function(x) x.FontSize(9.5F).FontFamily("Lato").FontColor("#16324F"))

                                               page.Header().Element(Sub(h) ComponerEncabezado(h, $"CONSTANCIA DE MATRÍCULA N° {idMatricula}", "Documento oficial de matrícula académica", $"Periodo: {periodoEst} | Estudiante: {codigoEst}", usuarioActual, fechaGen))

                                               page.Content().Column(Sub(col)
                                                                         col.Item().PaddingTop(10).Text("Se deja constancia de que el(la) estudiante se encuentra matriculado(a) en nuestra institución con los siguientes datos:").FontSize(10)

                                                                         col.Item().PaddingTop(10).Background("#F5FAFE").Border(0.8F).BorderColor("#D6E2EE").Padding(12).Column(Sub(c)
                                                                                                                                                                                    c.Item().Text($"Estudiante: {nombreEst}").FontSize(10.5F).Bold().FontColor("#0B3C78")
                                                                                                                                                                                    c.Item().PaddingTop(3).Text($"Código: {codigoEst}     |     DNI: {dniEst}")
                                                                                                                                                                                    c.Item().PaddingTop(3).Text($"Carrera Profesional: {carreraEst}")
                                                                                                                                                                                    c.Item().PaddingTop(3).Text($"Periodo Académico: {periodoEst}     |     Fecha de matrícula: {fechaMat:dd/MM/yyyy}     |     Estado: {estadoMat}")
                                                                                                                                                                                End Sub)

                                                                         col.Item().PaddingTop(14).Text("Detalle de Cursos Matriculados").FontSize(10.5F).Bold().FontColor("#0B3C78")

                                                                         col.Item().PaddingTop(6).Table(Sub(t)
                                                                                                            t.ColumnsDefinition(Sub(c)
                                                                                                                                    c.RelativeColumn(1.1F)
                                                                                                                                    c.RelativeColumn(3.2F)
                                                                                                                                    c.RelativeColumn(0.8F)
                                                                                                                                    c.RelativeColumn(0.9F)
                                                                                                                                    c.RelativeColumn(1.2F)
                                                                                                                                End Sub)
                                                                                                            t.Header(Sub(h)
                                                                                                                         For Each hdr As String In {"Código", "Curso", "Ciclo", "Créditos", "Estado"}
                                                                                                                             h.Cell().Background("#125FA8").Padding(6).Text(hdr).FontSize(9).Bold().FontColor(Colors.White)
                                                                                                                         Next
                                                                                                                     End Sub)
                                                                                                            If dtCursos IsNot Nothing Then
                                                                                                                For i As Integer = 0 To dtCursos.Rows.Count - 1
                                                                                                                    Dim r As DataRow = dtCursos.Rows(i)
                                                                                                                    Dim bg As String = If(i Mod 2 = 0, "#FFFFFF", "#F5FAFE")
                                                                                                                    t.Cell().Background(bg).Border(0.4F).BorderColor("#D6E2EE").Padding(5).Text(r("CodigoCurso").ToString())
                                                                                                                    t.Cell().Background(bg).Border(0.4F).BorderColor("#D6E2EE").Padding(5).Text(r("NombreCurso").ToString())
                                                                                                                    t.Cell().Background(bg).Border(0.4F).BorderColor("#D6E2EE").Padding(5).AlignCenter().Text(r("Ciclo").ToString())
                                                                                                                    t.Cell().Background(bg).Border(0.4F).BorderColor("#D6E2EE").Padding(5).AlignCenter().Text(r("Creditos").ToString())
                                                                                                                    t.Cell().Background(bg).Border(0.4F).BorderColor("#D6E2EE").Padding(5).Text(r("EstadoCurso").ToString())
                                                                                                                Next
                                                                                                            End If
                                                                                                        End Sub)

                                                                         col.Item().PaddingTop(12).Background("#EAF4FC").Border(0.8F).BorderColor("#125FA8").Padding(10).Row(Sub(r)
                                                                                                                                                                                 r.RelativeItem().Text($"Total de créditos matriculados: {totalCreditos}").Bold().FontColor("#0B3C78")
                                                                                                                                                                                 r.RelativeItem().AlignRight().Text($"Total a pagar: S/ {totalPagar:N2}").Bold().FontColor("#0B3C78")
                                                                                                                                                                             End Sub)

                                                                         col.Item().PaddingTop(35).AlignRight().Text($"Emitido el {DateTime.Now:dd 'de' MMMM 'de' yyyy}").FontSize(9.5F)
                                                                         col.Item().PaddingTop(45).AlignCenter().Width(220).BorderTop(1).PaddingTop(4).AlignCenter().Text("Secretaría Académica").Bold()
                                                                     End Sub)

                                               page.Footer().Element(Sub(f) ComponerPiePagina(f))
                                           End Sub)
                        End Sub).GeneratePdf(rutaArchivo)
    End Sub

    Private Shared Function ObtenerPesoColumna(colName As String) As Single
        Select Case colName.ToLowerInvariant()
            Case "estudiante", "curso", "carrera", "cursos", "direccion", "observacion", "correo", "personal"
                Return 2.0F
            Case "docente", "periodo", "evaluacion", "concepto", "area", "cargo", "distrito"
                Return 1.4F
            Case "codigo", "dni", "sexo", "aula", "diasemana", "estado", "estadoasistencia", "horainicio", "horafin", "nota", "porcentaje", "promediofinal"
                Return 0.9F
            Case "nromatricula", "nropago", "matricula"
                Return 0.8F
            Case Else
                Return 1.1F
        End Select
    End Function

    Private Shared Function EsColumnaNumerica(dc As DataColumn) As Boolean
        Return dc.DataType Is GetType(Decimal) OrElse dc.DataType Is GetType(Double) OrElse
               dc.DataType Is GetType(Integer) OrElse dc.DataType Is GetType(Long)
    End Function

    Private Shared Function FormatearNombreColumna(colName As String) As String
        Select Case colName
            Case "Codigo" : Return "Código"
            Case "FechaNacimiento" : Return "F. Nac."
            Case "Telefono" : Return "Teléfono"
            Case "Direccion" : Return "Dirección"
            Case "FechaIngreso" : Return "F. Ingreso"
            Case "NroMatricula" : Return "N° Mat."
            Case "FechaMatricula" : Return "Fecha"
            Case "TotalPagar" : Return "Total (S/)"
            Case "NroPago" : Return "N° Pago"
            Case "Matricula" : Return "Matrícula"
            Case "FechaPago" : Return "Fecha"
            Case "MetodoPago" : Return "Método"
            Case "NumeroOperacion" : Return "Operación"
            Case "TotalPagado" : Return "Pagado (S/)"
            Case "SaldoPendiente" : Return "Saldo (S/)"
            Case "EstadoAsistencia" : Return "Estado"
            Case "Observacion" : Return "Observación"
            Case "Evaluacion" : Return "Evaluación"
            Case "Porcentaje" : Return "Peso %"
            Case "PromedioFinal" : Return "Prom. Final"
            Case "FechaRegistro" : Return "Fecha"
            Case "DiaSemana" : Return "Día"
            Case "HoraInicio" : Return "Inicio"
            Case "HoraFin" : Return "Fin"
            Case "Area" : Return "Área"
            Case "HoraEntrada" : Return "Entrada"
            Case "HoraSalida" : Return "Salida"
            Case Else : Return colName
        End Select
    End Function

    Private Shared Function FormatearValorCelda(dc As DataColumn, valor As Object) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return "--"
        Dim colName As String = dc.ColumnName
        If TypeOf valor Is DateTime Then
            Dim dtVal As DateTime = DirectCast(valor, DateTime)
            If colName = "HoraInicio" OrElse colName = "HoraFin" OrElse colName = "HoraEntrada" OrElse colName = "HoraSalida" Then
                Return dtVal.ToString("HH:mm")
            End If
            Return dtVal.ToString("dd/MM/yyyy")
        End If
        If TypeOf valor Is Decimal Then
            Return DirectCast(valor, Decimal).ToString("N2")
        End If
        If TypeOf valor Is Double Then
            Return DirectCast(valor, Double).ToString("0.00")
        End If
        Return valor.ToString()
    End Function

End Class
