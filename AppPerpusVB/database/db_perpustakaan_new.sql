CREATE DATABASE IF NOT EXISTS `db_perpustakaan_new`;

USE `db_perpustakaan_new`;

/*Table structure for table `anggota` */

DROP TABLE IF EXISTS `anggota`;

CREATE TABLE `anggota` (
  `ID_Anggota` CHAR(10) NOT NULL,
  `Nama_Anggota` VARCHAR(45) NOT NULL,
  `Email` VARCHAR(45) NOT NULL,
  `Telepon` VARCHAR(15) NOT NULL,
  `Jenis_Kelamin` VARCHAR(15) DEFAULT NULL,
  `Tanggal_Bergabung` DATE NOT NULL,
  PRIMARY KEY (`ID_Anggota`)
);

/*Table structure for table `kategori` */

DROP TABLE IF EXISTS `kategori`;

CREATE TABLE `kategori` (
  `ID_Kategori` CHAR(10) NOT NULL,
  `Nama_Kategori` VARCHAR(45) NOT NULL,
  `Deskripsi_Kategori` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`ID_Kategori`)
);

/*Table structure for table `penerbit` */

DROP TABLE IF EXISTS `penerbit`;

CREATE TABLE `penerbit` (
  `ID_Penerbit` CHAR(10) NOT NULL,
  `Nama_Penerbit` VARCHAR(45) DEFAULT NULL,
  `Situs_Penerbit` VARCHAR(45) DEFAULT NULL,
  PRIMARY KEY (`ID_Penerbit`)
);

/*Table structure for table `user` */

DROP TABLE IF EXISTS `user`;

CREATE TABLE `user` (
  `ID_User` CHAR(10) NOT NULL,
  `Nama_User` VARCHAR(45) NOT NULL,
  `Username` VARCHAR(45) NOT NULL,
  `Email` VARCHAR(45) NOT NULL,
  `Password` CHAR(100) NOT NULL,
  `Level` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`ID_User`)
);

INSERT INTO USER (ID_User, Nama_User, Username, Email, PASSWORD, LEVEL)
VALUES ('USR2310001', 'Administrator', 'admin', 'admin@gmail.com', MD5('admin'), 'Admin'),
('USR2310002', 'Teguh', 'teguh', 'teguh@gmail.com', MD5('teguh'), 'User');

/*Table structure for table `buku` */

DROP TABLE IF EXISTS `buku`;

CREATE TABLE `buku` (
  `ID_Buku` CHAR(10) NOT NULL,
  `Judul_Buku` VARCHAR(255) NOT NULL,
  `Pengarang_Buku` VARCHAR(45) NOT NULL,
  `Tahun_Terbit` VARCHAR(20) NOT NULL,
  `ID_Kategori` CHAR(10) NOT NULL,
  `ID_Penerbit` CHAR(10) NOT NULL,
  `Stok` INT NOT NULL,
  `Gambar` LONGBLOB,
  PRIMARY KEY (`ID_Buku`),
  KEY `fk_Buku_Kategori1_idx` (`ID_Kategori`),
  KEY `fk_Buku_Penerbit1_idx` (`ID_Penerbit`),
  CONSTRAINT `fk_Buku_Kategori1` FOREIGN KEY (`ID_Kategori`) REFERENCES `kategori` (`ID_Kategori`),
  CONSTRAINT `fk_Buku_Penerbit1` FOREIGN KEY (`ID_Penerbit`) REFERENCES `penerbit` (`ID_Penerbit`)
);

/*Table structure for table `peminjaman` */

DROP TABLE IF EXISTS `peminjaman`;

CREATE TABLE `peminjaman` (
  `ID_Peminjaman` CHAR(10) NOT NULL,
  `Tanggal_Peminjaman` DATE NOT NULL,
  `Tanggal_Pengembalian` DATE NOT NULL,
  `Total_Pinjam` INT NOT NULL,
  `ID_Anggota` CHAR(10) NOT NULL,
  `ID_User` CHAR(10) NOT NULL,
  PRIMARY KEY (`ID_Peminjaman`),
  KEY `fk_Peminjaman_User_idx` (`ID_User`),
  KEY `fk_Peminjaman_Anggota1_idx` (`ID_Anggota`),
  CONSTRAINT `fk_Peminjaman_Anggota1` FOREIGN KEY (`ID_Anggota`) REFERENCES `anggota` (`ID_Anggota`),
  CONSTRAINT `fk_Peminjaman_User` FOREIGN KEY (`ID_User`) REFERENCES `user` (`ID_User`)
);

/*Table structure for table `detail_peminjaman` */

DROP TABLE IF EXISTS `detail_peminjaman`;

CREATE TABLE `detail_peminjaman` (
  `ID_Peminjaman` CHAR(10) NOT NULL,
  `ID_Buku` CHAR(10) NOT NULL,
  `Jumlah_Pinjam` INT NOT NULL,
  `Status_Peminjaman` VARCHAR(45) NOT NULL,
  KEY `fk_Detail_Peminjaman_Buku1_idx` (`ID_Buku`),
  KEY `ID_Peminjaman` (`ID_Peminjaman`),
  CONSTRAINT `detail_peminjaman_ibfk_1` FOREIGN KEY (`ID_Peminjaman`) REFERENCES `peminjaman` (`ID_Peminjaman`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_Detail_Peminjaman_Buku1` FOREIGN KEY (`ID_Buku`) REFERENCES `buku` (`ID_Buku`) ON DELETE CASCADE ON UPDATE CASCADE
);

/*Table structure for table `pengembalian` */

DROP TABLE IF EXISTS `pengembalian`;

CREATE TABLE `pengembalian` (
  `ID_Pengembalian` CHAR(10) NOT NULL,
  `Tanggal_Dikembalikan` DATE NOT NULL,
  `ID_Peminjaman` CHAR(10) NOT NULL,
  `ID_User` CHAR(10) NOT NULL,
  PRIMARY KEY (`ID_Pengembalian`),
  KEY `fk_Pengembalian_Peminjaman1_idx` (`ID_Peminjaman`),
  KEY `ID_User` (`ID_User`),
  CONSTRAINT `fk_Pengembalian_Peminjaman1` FOREIGN KEY (`ID_Peminjaman`) REFERENCES `peminjaman` (`ID_Peminjaman`),
  CONSTRAINT `pengembalian_ibfk_1` FOREIGN KEY (`ID_User`) REFERENCES `user` (`ID_User`)
);

/*Table structure for table `detail_pengembalian` */

DROP TABLE IF EXISTS `detail_pengembalian`;

CREATE TABLE `detail_pengembalian` (
  `ID_Pengembalian` CHAR(10) NOT NULL,
  `ID_Buku` CHAR(10) NOT NULL,
  `Jumlah_Kembali` INT NOT NULL,
  `Jumlah_Denda` DOUBLE NOT NULL,
  KEY `fk_Detail_Pengembalian_Buku1_idx` (`ID_Buku`),
  KEY `ID_Pengembalian` (`ID_Pengembalian`),
  CONSTRAINT `detail_pengembalian_ibfk_1` FOREIGN KEY (`ID_Pengembalian`) REFERENCES `pengembalian` (`ID_Pengembalian`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `detail_pengembalian_ibfk_2` FOREIGN KEY (`ID_Buku`) REFERENCES `buku` (`ID_Buku`) ON DELETE CASCADE ON UPDATE CASCADE
);

/*Table structure for table `sementara` */

DROP TABLE IF EXISTS `sementara`;

CREATE TABLE `sementara` (
  `ID_Buku` CHAR(10) NOT NULL,
  `Judul_Buku` VARCHAR(100) NOT NULL,
  `Pengarang_Buku` VARCHAR(45) NOT NULL,
  `Penerbit_Buku` VARCHAR(45) NOT NULL,
  `Jumlah_Pinjam` INT NOT NULL,
  `Status_Pinjam` VARCHAR(45) NOT NULL,
  KEY `fk_Sementara_Buku1_idx` (`ID_Buku`),
  CONSTRAINT `fk_Sementara_Buku1` FOREIGN KEY (`ID_Buku`) REFERENCES `buku` (`ID_Buku`)
);

/* Trigger structure for table `detail_peminjaman` */

DELIMITER $$

/*!50003 DROP TRIGGER*//*!50032 IF EXISTS */ /*!50003 `update_stok_pinjam` */$$

/*!50003 CREATE */ /*!50017 DEFINER = 'root'@'localhost' */ /*!50003 TRIGGER `update_stok_pinjam` AFTER INSERT ON `detail_peminjaman` FOR EACH ROW BEGIN
	UPDATE buku SET Stok = Stok-NEW.Jumlah_Pinjam
    WHERE ID_Buku=NEW.ID_Buku;
END */$$


DELIMITER ;

/* Trigger structure for table `detail_pengembalian` */

DELIMITER $$

/*!50003 DROP TRIGGER*//*!50032 IF EXISTS */ /*!50003 `update_stok_kembali` */$$

/*!50003 CREATE */ /*!50017 DEFINER = 'root'@'localhost' */ /*!50003 TRIGGER `update_stok_kembali` AFTER INSERT ON `detail_pengembalian` FOR EACH ROW BEGIN
	UPDATE buku SET Stok = Stok+NEW.Jumlah_Kembali
    WHERE ID_Buku=NEW.ID_Buku;
END */$$

