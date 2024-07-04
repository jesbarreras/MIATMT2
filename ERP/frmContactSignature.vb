Imports System.IO
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Bcpg.OpenPgp
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class FrmContactSignature
    Private Sub FrmContactSignature_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        viewSignature()

    End Sub

    Private Sub viewSignature()

        Try

            Dim myData As New DataTable
            Dim myAdapter As New MySql.Data.MySqlClient.MySqlDataAdapter
            Dim myCmd As New MySqlCommand
            Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

            conn.Open()
            myCmd.CommandText = "SELECT fldSignature FROM tblContactPersons WHERE fldId = @fldId LIMIT 1"
            myCmd.Parameters.AddWithValue("@fldId", txtId.Text)
            myCmd.Connection = conn

            Dim pictureData As Byte() = DirectCast(myCmd.ExecuteScalar(), Byte())

            conn.Close()

            Dim picture As Image = Nothing

            'Create a stream in memory containing the bytes that comprise the image.
            Using stream As New IO.MemoryStream(pictureData)
                'Read the stream and create an Image object from the data.
                picture = Image.FromStream(stream)

                PictureBox1.Image = picture

            End Using

        Catch ex As Exception

        End Try

    End Sub

    Private Sub PictureBox1_DoubleClick(sender As Object, e As EventArgs) Handles PictureBox1.DoubleClick

        Try

            If OpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                ResizeImageProfile(OpenFileDialog1.FileName, 400, 400)

                Dim ImageStream As System.IO.Stream
                OpenFileDialog1.FileName = (New System.IO.FileInfo(OpenFileDialog1.FileName)).DirectoryName & "\" & txtId.Text + ".png"

                'If OpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                ImageStream = OpenFileDialog1.OpenFile()
                PictureBox1.Image = Image.FromStream(ImageStream)
                'End If

                ImageStream.Dispose()

                SavePicture()
            End If
        Catch ex As Exception
            RadMessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub ResizeImageProfile(ByVal fileName As String, ByVal width As Integer, ByVal height As Integer)
        Try
            'following code resizes picture to fit
            Dim bm As New Bitmap(fileName)
            Dim thumb As New Bitmap(width, height)
            Dim g As Graphics = Graphics.FromImage(thumb)

            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic

            g.DrawImage(bm, New Rectangle(0, 0, width, height), New Rectangle(0, 0, bm.Width, bm.Height), GraphicsUnit.Pixel)
            g.Dispose()
            bm.Dispose()

            Dim myPath = (New System.IO.FileInfo(OpenFileDialog1.FileName)).DirectoryName

            'image path.
            thumb.Save(myPath & "\" & txtId.Text & ".png", System.Drawing.Imaging.ImageFormat.Png) 'can use any image format 

            thumb.Dispose()

        Catch ex As Exception
            RadMessageBox.Show(ex.Message)
        End Try


    End Sub

    Private Sub SavePicture()

        Dim signature As String

        signature = OpenFileDialog1.FileName

        If Not signature = "" Then
            Dim myCmd As New MySqlCommand

            Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

            myCmd.CommandText = "UPDATE tblContactPersons SET fldSignature = @fldSignature WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", txtId.Text)
            myCmd.Connection = conn

            Dim FileSize As UInt32
            Dim rawData() As Byte
            Dim fs As FileStream

            fs = New FileStream(OpenFileDialog1.FileName, FileMode.Open, FileAccess.Read)
            FileSize = Convert.ToUInt32(fs.Length)

            rawData = New Byte(CInt(FileSize)) {}
            fs.Read(rawData, 0, Convert.ToInt32(FileSize))
            fs.Close()

            conn.Open()
            myCmd.Parameters.AddWithValue("@fldSignature", rawData)

            myCmd.ExecuteNonQuery()
            conn.Close()

            fs.Dispose()

        End If

    End Sub
End Class
