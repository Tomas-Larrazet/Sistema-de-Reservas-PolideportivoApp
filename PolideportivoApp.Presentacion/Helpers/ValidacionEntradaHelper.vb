Imports System
Imports System.Text
Imports System.Windows.Forms

Namespace Helpers
    ''' <summary>
    ''' Provee restricciones de entrada en tiempo real (teclado y pegado) para controles TextBox.
    ''' </summary>
    Public Class ValidacionEntradaHelper
        Private Shared _sanitizando As Boolean = False

        ''' <summary>
        ''' Restringe un TextBox exclusivamente a dígitos numéricos (0-9), ideal para DNI y Teléfono.
        ''' </summary>
        Public Shared Sub ConfigurarSoloNumeros(txt As TextBox, Optional maxLen As Integer = 0)
            If txt Is Nothing Then Return
            If maxLen > 0 Then txt.MaxLength = maxLen

            AddHandler txt.KeyPress, Sub(sender As Object, e As KeyPressEventArgs)
                                         If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
                                             e.Handled = True
                                         End If
                                     End Sub

            AddHandler txt.TextChanged, Sub(sender As Object, e As EventArgs)
                                            If _sanitizando Then Return
                                            Dim original As String = txt.Text
                                            If String.IsNullOrEmpty(original) Then Return

                                            Dim sb As New StringBuilder(original.Length)
                                            For Each c As Char In original
                                                If Char.IsDigit(c) Then
                                                    sb.Append(c)
                                                End If
                                            Next

                                            Dim limpio As String = sb.ToString()
                                            If maxLen > 0 AndAlso limpio.Length > maxLen Then
                                                limpio = limpio.Substring(0, maxLen)
                                            End If

                                            If limpio <> original Then
                                                AplicarTextoSanitizado(txt, limpio)
                                            End If
                                        End Sub
        End Sub

        ''' <summary>
        ''' Restringe un TextBox únicamente a letras (incluyendo acentos y ñ), espacios simples y apóstrofes.
        ''' </summary>
        Public Shared Sub ConfigurarSoloLetras(txt As TextBox, Optional maxLen As Integer = 0)
            If txt Is Nothing Then Return
            If maxLen > 0 Then txt.MaxLength = maxLen

            AddHandler txt.KeyPress, Sub(sender As Object, e As KeyPressEventArgs)
                                         If Char.IsControl(e.KeyChar) Then Return

                                         Dim esLetra As Boolean = Char.IsLetter(e.KeyChar)
                                         Dim esEspacio As Boolean = (e.KeyChar = " "c)
                                         Dim esApostrofe As Boolean = (e.KeyChar = "'"c)

                                         If Not (esLetra OrElse esEspacio OrElse esApostrofe) Then
                                             e.Handled = True
                                             Return
                                         End If

                                         ' Evitar espacio al inicio o doble espacio consecutivo
                                         If esEspacio Then
                                             If txt.SelectionStart = 0 Then
                                                 e.Handled = True
                                             ElseIf txt.SelectionStart > 0 AndAlso txt.SelectionStart <= txt.Text.Length AndAlso txt.Text(txt.SelectionStart - 1) = " "c Then
                                                 e.Handled = True
                                             End If
                                         End If
                                     End Sub

            AddHandler txt.TextChanged, Sub(sender As Object, e As EventArgs)
                                            If _sanitizando Then Return
                                            Dim original As String = txt.Text
                                            If String.IsNullOrEmpty(original) Then Return

                                            Dim sb As New StringBuilder(original.Length)
                                            Dim prevEspacio As Boolean = True
                                            For Each c As Char In original
                                                If Char.IsLetter(c) OrElse c = "'"c Then
                                                    sb.Append(c)
                                                    prevEspacio = False
                                                ElseIf c = " "c AndAlso Not prevEspacio Then
                                                    sb.Append(c)
                                                    prevEspacio = True
                                                End If
                                            Next

                                            Dim limpio As String = sb.ToString()
                                            If maxLen > 0 AndAlso limpio.Length > maxLen Then
                                                limpio = limpio.Substring(0, maxLen)
                                            End If

                                            If limpio <> original Then
                                                AplicarTextoSanitizado(txt, limpio)
                                            End If
                                        End Sub
        End Sub

        ''' <summary>
        ''' Restringe un TextBox a montos decimales positivos con un único separador decimal (coma o punto) y hasta N decimales.
        ''' </summary>
        Public Shared Sub ConfigurarDecimalPositivo(txt As TextBox, Optional maxDecimales As Integer = 2, Optional maxLen As Integer = 12)
            If txt Is Nothing Then Return
            If maxLen > 0 Then txt.MaxLength = maxLen

            AddHandler txt.KeyPress, Sub(sender As Object, e As KeyPressEventArgs)
                                         If Char.IsControl(e.KeyChar) Then Return

                                         Dim esSep As Boolean = (e.KeyChar = ","c OrElse e.KeyChar = "."c)
                                         If Not Char.IsDigit(e.KeyChar) AndAlso Not esSep Then
                                             e.Handled = True
                                             Return
                                         End If

                                         Dim textoSinSeleccion As String = txt.Text.Remove(txt.SelectionStart, txt.SelectionLength)

                                         If esSep Then
                                             ' No permitir separador al inicio ni más de un separador
                                             If txt.SelectionStart = 0 OrElse textoSinSeleccion.Contains(",") OrElse textoSinSeleccion.Contains(".") Then
                                                 e.Handled = True
                                             End If
                                             Return
                                         End If

                                         ' Limitar cantidad de decimales luego del separador
                                         Dim idxSep As Integer = textoSinSeleccion.IndexOfAny(New Char() {","c, "."c})
                                         If idxSep >= 0 AndAlso txt.SelectionStart > idxSep Then
                                             Dim decimalesActuales As Integer = textoSinSeleccion.Length - idxSep - 1
                                             If decimalesActuales >= maxDecimales Then
                                                 e.Handled = True
                                             End If
                                         End If
                                     End Sub

            AddHandler txt.TextChanged, Sub(sender As Object, e As EventArgs)
                                            If _sanitizando Then Return
                                            Dim original As String = txt.Text
                                            If String.IsNullOrEmpty(original) Then Return

                                            Dim sb As New StringBuilder(original.Length)
                                            Dim tieneSep As Boolean = False
                                            Dim cantDec As Integer = 0

                                            For Each c As Char In original
                                                If Char.IsDigit(c) Then
                                                    If tieneSep Then
                                                        If cantDec < maxDecimales Then
                                                            sb.Append(c)
                                                            cantDec += 1
                                                        End If
                                                    Else
                                                        sb.Append(c)
                                                    End If
                                                ElseIf (c = ","c OrElse c = "."c) AndAlso Not tieneSep AndAlso sb.Length > 0 Then
                                                    sb.Append(c)
                                                    tieneSep = True
                                                End If
                                            Next

                                            Dim limpio As String = sb.ToString()
                                            If limpio <> original Then
                                                AplicarTextoSanitizado(txt, limpio)
                                            End If
                                        End Sub
        End Sub

        ''' <summary>
        ''' Impide ingresar espacios en blanco (ideal para campos de Email).
        ''' </summary>
        Public Shared Sub ConfigurarSinEspacios(txt As TextBox)
            If txt Is Nothing Then Return

            AddHandler txt.KeyPress, Sub(sender As Object, e As KeyPressEventArgs)
                                         If Char.IsWhiteSpace(e.KeyChar) Then
                                             e.Handled = True
                                         End If
                                     End Sub

            AddHandler txt.TextChanged, Sub(sender As Object, e As EventArgs)
                                            If _sanitizando Then Return
                                            Dim original As String = txt.Text
                                            If original.IndexOf(" "c) >= 0 Then
                                                AplicarTextoSanitizado(txt, original.Replace(" ", ""))
                                            End If
                                        End Sub
        End Sub

        ''' <summary>
        ''' Permite letras, números, espacios y puntuación habitual para títulos de canchas o actividades (- . / ( )).
        ''' </summary>
        Public Shared Sub ConfigurarTituloAlfanumerico(txt As TextBox, Optional maxLen As Integer = 100)
            If txt Is Nothing Then Return
            If maxLen > 0 Then txt.MaxLength = maxLen

            AddHandler txt.KeyPress, Sub(sender As Object, e As KeyPressEventArgs)
                                         If Char.IsControl(e.KeyChar) Then Return
                                         Dim c As Char = e.KeyChar
                                         Dim valido As Boolean = Char.IsLetterOrDigit(c) OrElse c = " "c OrElse c = "-"c OrElse c = "."c OrElse c = "/"c OrElse c = "("c OrElse c = ")"c
                                         If Not valido Then
                                             e.Handled = True
                                             Return
                                         End If
                                         If c = " "c AndAlso txt.SelectionStart = 0 Then
                                             e.Handled = True
                                         End If
                                     End Sub

            AddHandler txt.TextChanged, Sub(sender As Object, e As EventArgs)
                                            If _sanitizando Then Return
                                            Dim original As String = txt.Text
                                            If String.IsNullOrEmpty(original) Then Return

                                            Dim sb As New StringBuilder(original.Length)
                                            For Each c As Char In original
                                                If Char.IsLetterOrDigit(c) OrElse c = " "c OrElse c = "-"c OrElse c = "."c OrElse c = "/"c OrElse c = "("c OrElse c = ")"c Then
                                                    If Not (c = " "c AndAlso sb.Length = 0) Then
                                                        sb.Append(c)
                                                    End If
                                                End If
                                            Next

                                            Dim limpio As String = sb.ToString()
                                            If limpio <> original Then
                                                AplicarTextoSanitizado(txt, limpio)
                                            End If
                                        End Sub
        End Sub

        ''' <summary>
        ''' Impide ingresar caracteres inválidos de Windows en nombres de archivo.
        ''' </summary>
        Public Shared Sub ConfigurarNombreArchivo(txt As TextBox)
            If txt Is Nothing Then Return
            Dim invalidos As Char() = System.IO.Path.GetInvalidFileNameChars()

            AddHandler txt.KeyPress, Sub(sender As Object, e As KeyPressEventArgs)
                                         If Char.IsControl(e.KeyChar) Then Return
                                         If Array.IndexOf(invalidos, e.KeyChar) >= 0 Then
                                             e.Handled = True
                                         End If
                                     End Sub

            AddHandler txt.TextChanged, Sub(sender As Object, e As EventArgs)
                                            If _sanitizando Then Return
                                            Dim original As String = txt.Text
                                            If String.IsNullOrEmpty(original) Then Return

                                            Dim sb As New StringBuilder(original.Length)
                                            For Each c As Char In original
                                                If Array.IndexOf(invalidos, c) < 0 Then
                                                    sb.Append(c)
                                                End If
                                            Next

                                            Dim limpio As String = sb.ToString()
                                            If limpio <> original Then
                                                AplicarTextoSanitizado(txt, limpio)
                                            End If
                                        End Sub
        End Sub

        Private Shared Sub AplicarTextoSanitizado(txt As TextBox, limpio As String)
            _sanitizando = True
            Try
                Dim pos As Integer = txt.SelectionStart
                Dim diff As Integer = txt.Text.Length - limpio.Length
                txt.Text = limpio
                txt.SelectionStart = Math.Max(0, Math.Min(limpio.Length, pos - Math.Max(0, diff)))
            Finally
                _sanitizando = False
            End Try
        End Sub
    End Class
End Namespace
