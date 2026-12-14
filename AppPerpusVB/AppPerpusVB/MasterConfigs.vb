''' <summary>Definisi lima master data: Anggota, Kategori, Penerbit, Buku, Petugas.</summary>
Public Module MasterConfigs

    Public Function Anggota() As MasterConfig
        Return New MasterConfig With {
            .Title = "Anggota",
            .Table = "anggota",
            .PkColumn = "ID_Anggota",
            .IdPrefix = "AGT",
            .IdDigits = 3,
            .IdLabel = "ID Anggota",
            .ListSelect = "SELECT ID_Anggota, Nama_Anggota, Email, Telepon, Jenis_Kelamin, Tanggal_Bergabung FROM anggota",
            .OrderBy = "ID_Anggota",
            .SearchColumns = New String() {"ID_Anggota", "Nama_Anggota", "Email", "Telepon"},
            .Columns = New List(Of GridCol) From {
                New GridCol("ID Anggota", "ID_Anggota"),
                New GridCol("Nama Anggota", "Nama_Anggota"),
                New GridCol("Email", "Email"),
                New GridCol("Telepon", "Telepon"),
                New GridCol("Jenis Kelamin", "Jenis_Kelamin"),
                New GridCol("Tanggal Bergabung", "Tanggal_Bergabung")
            },
            .Fields = New List(Of FieldDef) From {
                New FieldDef With {.Column = "Nama_Anggota", .Label = "Nama Anggota", .Placeholder = "Masukkan Nama Anggota", .MaxLength = 45},
                New FieldDef With {.Column = "Email", .Label = "Email", .Placeholder = "Masukkan Email", .MaxLength = 45, .IsEmail = True},
                New FieldDef With {.Column = "Telepon", .Label = "Telepon", .Placeholder = "Masukkan Telepon", .Kind = FieldKind.Angka, .MaxLength = 15},
                New FieldDef With {.Column = "Jenis_Kelamin", .Label = "Jenis Kelamin", .Kind = FieldKind.Radio, .Items = New String() {"Laki - laki", "Perempuan"}},
                New FieldDef With {.Column = "Tanggal_Bergabung", .Label = "Tanggal Bergabung", .Kind = FieldKind.Tanggal}
            }
        }
    End Function

    Public Function Kategori() As MasterConfig
        Return New MasterConfig With {
            .Title = "Kategori",
            .Table = "kategori",
            .PkColumn = "ID_Kategori",
            .IdPrefix = "KTG",
            .IdDigits = 3,
            .IdLabel = "ID Kategori",
            .ListSelect = "SELECT ID_Kategori, Nama_Kategori, Deskripsi_Kategori FROM kategori",
            .OrderBy = "ID_Kategori",
            .SearchColumns = New String() {"Nama_Kategori", "Deskripsi_Kategori"},
            .UniqueColumn = "Nama_Kategori",
            .UniqueLabel = "Nama kategori",
            .Columns = New List(Of GridCol) From {
                New GridCol("ID Kategori", "ID_Kategori"),
                New GridCol("Nama Kategori", "Nama_Kategori"),
                New GridCol("Deskripsi Kategori", "Deskripsi_Kategori")
            },
            .Fields = New List(Of FieldDef) From {
                New FieldDef With {.Column = "Nama_Kategori", .Label = "Nama Kategori", .Placeholder = "Masukkan Nama Kategori", .MaxLength = 45},
                New FieldDef With {.Column = "Deskripsi_Kategori", .Label = "Deskripsi Kategori", .Placeholder = "Masukkan Deskripsi Kategori", .MaxLength = 255}
            }
        }
    End Function

    Public Function Penerbit() As MasterConfig
        Return New MasterConfig With {
            .Title = "Penerbit",
            .Table = "penerbit",
            .PkColumn = "ID_Penerbit",
            .IdPrefix = "PBT",
            .IdDigits = 3,
            .IdLabel = "ID Penerbit",
            .ListSelect = "SELECT ID_Penerbit, Nama_Penerbit, Situs_Penerbit FROM penerbit",
            .OrderBy = "ID_Penerbit",
            .SearchColumns = New String() {"Nama_Penerbit", "Situs_Penerbit"},
            .UniqueColumn = "Nama_Penerbit",
            .UniqueLabel = "Nama penerbit",
            .Columns = New List(Of GridCol) From {
                New GridCol("ID Penerbit", "ID_Penerbit"),
                New GridCol("Nama Penerbit", "Nama_Penerbit"),
                New GridCol("Situs Penerbit", "Situs_Penerbit")
            },
            .Fields = New List(Of FieldDef) From {
                New FieldDef With {.Column = "Nama_Penerbit", .Label = "Nama Penerbit", .Placeholder = "Masukkan Nama Penerbit", .MaxLength = 45},
                New FieldDef With {.Column = "Situs_Penerbit", .Label = "Situs Penerbit", .Placeholder = "Masukkan Situs Penerbit", .MaxLength = 100}
            }
        }
    End Function

    Public Function Buku() As MasterConfig
        Return New MasterConfig With {
            .Title = "Buku",
            .DeleteWarning = "Perhatian: menghapus buku juga akan menghapus seluruh riwayat peminjaman buku ini.",
            .Table = "buku",
            .PkColumn = "ID_Buku",
            .IdPrefix = "BK",
            .IdDigits = 4,
            .IdLabel = "ID Buku",
            .ListSelect = "SELECT bk.ID_Buku, bk.Gambar, bk.Judul_Buku, bk.Pengarang_Buku, bk.Tahun_Terbit, " &
                          "ktg.Nama_Kategori, pnb.Nama_Penerbit, bk.Stok " &
                          "FROM buku bk " &
                          "INNER JOIN kategori ktg ON ktg.ID_Kategori = bk.ID_Kategori " &
                          "INNER JOIN penerbit pnb ON pnb.ID_Penerbit = bk.ID_Penerbit",
            .OrderBy = "ID_Buku",
            .SearchColumns = New String() {"ID_Buku", "Judul_Buku", "Pengarang_Buku"},
            .Columns = New List(Of GridCol) From {
                New GridCol("ID Buku", "ID_Buku"),
                New GridCol("Gambar", "Gambar", True),
                New GridCol("Judul", "Judul_Buku"),
                New GridCol("Pengarang", "Pengarang_Buku"),
                New GridCol("Tahun", "Tahun_Terbit"),
                New GridCol("Kategori", "Nama_Kategori"),
                New GridCol("Penerbit", "Nama_Penerbit"),
                New GridCol("Stok", "Stok")
            },
            .Fields = New List(Of FieldDef) From {
                New FieldDef With {.Column = "Judul_Buku", .Label = "Judul Buku", .Placeholder = "Masukkan Judul Buku", .MaxLength = 100},
                New FieldDef With {.Column = "Pengarang_Buku", .Label = "Pengarang", .Placeholder = "Masukkan Pengarang", .MaxLength = 45},
                New FieldDef With {.Column = "Tahun_Terbit", .Label = "Tahun Terbit", .Placeholder = "Contoh: 2024", .Kind = FieldKind.Angka, .MaxLength = 4},
                New FieldDef With {.Column = "ID_Kategori", .Label = "Kategori", .Kind = FieldKind.PilihanSql,
                                   .ComboSql = "SELECT ID_Kategori, Nama_Kategori FROM kategori ORDER BY Nama_Kategori"},
                New FieldDef With {.Column = "ID_Penerbit", .Label = "Penerbit", .Kind = FieldKind.PilihanSql,
                                   .ComboSql = "SELECT ID_Penerbit, Nama_Penerbit FROM penerbit ORDER BY Nama_Penerbit"},
                New FieldDef With {.Column = "Stok", .Label = "Stok", .Placeholder = "Masukkan Stok", .Kind = FieldKind.Angka, .MaxLength = 6},
                New FieldDef With {.Column = "Gambar", .Label = "Gambar Sampul", .Kind = FieldKind.Gambar}
            }
        }
    End Function

    Public Function Petugas() As MasterConfig
        Return New MasterConfig With {
            .Title = "Petugas",
            .ExtraButtonText = "RESET PASSWORD",
            .ExtraButtonAction = AddressOf ResetPassword.Jalankan,
            .Table = "user",
            .PkColumn = "ID_User",
            .IdPrefix = "USR",
            .IdDigits = 3,
            .IdLabel = "ID Petugas",
            .ListSelect = "SELECT ID_User, Nama_User, Username, Email, Level FROM `user`",
            .OrderBy = "ID_User",
            .SearchColumns = New String() {"Nama_User", "Email"},
            .UniqueColumn = "Username",
            .UniqueLabel = "Username",
            .Columns = New List(Of GridCol) From {
                New GridCol("ID Petugas", "ID_User"),
                New GridCol("Nama Petugas", "Nama_User"),
                New GridCol("Username", "Username"),
                New GridCol("Email", "Email"),
                New GridCol("Level", "Level")
            },
            .Fields = New List(Of FieldDef) From {
                New FieldDef With {.Column = "Nama_User", .Label = "Nama Petugas", .Placeholder = "Masukkan Nama Petugas", .MaxLength = 45},
                New FieldDef With {.Column = "Username", .Label = "Username", .Placeholder = "Masukkan Username", .MaxLength = 45},
                New FieldDef With {.Column = "Email", .Label = "Email", .Placeholder = "Masukkan Email", .MaxLength = 45, .IsEmail = True},
                New FieldDef With {.Column = "Password", .Label = "Password", .Placeholder = "Masukkan Password", .Kind = FieldKind.Sandi, .EditableOnUpdate = False},
                New FieldDef With {.Column = "Level", .Label = "Level", .Kind = FieldKind.Pilihan, .Items = New String() {"Admin", "User"}}
            }
        }
    End Function

End Module
