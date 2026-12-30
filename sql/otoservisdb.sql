-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Anamakine: 127.0.0.1
-- Üretim Zamanı: 30 Ara 2026, 20:18:59
-- Sunucu sürümü: 10.11.19-MariaDB
-- PHP Sürümü: 8.5.13

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Veritabanı: `otoservisdb`
--

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `araclar`
--

CREATE TABLE `araclar` (
  `Id` int(11) NOT NULL,
  `MusteriId` int(11) NOT NULL,
  `Plaka` varchar(15) NOT NULL,
  `Marka` varchar(50) NOT NULL,
  `Model` varchar(50) NOT NULL,
  `Yil` int(11) DEFAULT NULL,
  `Kilometre` int(11) DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

--
-- Tablo döküm verisi `araclar`
--

INSERT INTO `araclar` (`Id`, `MusteriId`, `Plaka`, `Marka`, `Model`, `Yil`, `Kilometre`) VALUES
(1, 1, '38 AGA 941', 'Honda', 'Civic', 2010, 170000);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `hizmetler`
--

CREATE TABLE `hizmetler` (
  `Id` int(11) NOT NULL,
  `HizmetAdi` varchar(100) NOT NULL,
  `TahminiSureDk` int(11) DEFAULT 60,
  `TahminiUcret` decimal(10,2) DEFAULT 0.00
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

--
-- Tablo döküm verisi `hizmetler`
--

INSERT INTO `hizmetler` (`Id`, `HizmetAdi`, `TahminiSureDk`, `TahminiUcret`) VALUES
(1, 'Periyodik Yag ve Filtre Bakimi', 60, 2500.00),
(2, 'Fren Balata ve Disk Degisimi', 90, 3200.00),
(3, 'Agir Bakim (Triger Seti)', 240, 8500.00),
(4, 'Bilgisayarli Ariza Tespiti', 30, 750.00);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `kullanicilar`
--

CREATE TABLE `kullanicilar` (
  `Id` int(11) NOT NULL,
  `AdSoyad` varchar(100) NOT NULL,
  `KullaniciAdi` varchar(50) NOT NULL,
  `SifreHash` varchar(255) NOT NULL,
  `Rol` enum('Patron','Calisan') NOT NULL DEFAULT 'Calisan',
  `GuvenlikSorusu` varchar(200) NOT NULL,
  `GuvenlikCevapHash` varchar(255) NOT NULL,
  `Aktif` tinyint(1) NOT NULL DEFAULT 1,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

--
-- Tablo döküm verisi `kullanicilar`
--

INSERT INTO `kullanicilar` (`Id`, `AdSoyad`, `KullaniciAdi`, `SifreHash`, `Rol`, `GuvenlikSorusu`, `GuvenlikCevapHash`, `Aktif`, `OlusturmaTarihi`) VALUES
(1, 'Metin Yıldız', 'patron', 'WkmVrQRpnwj28kMLNvFo4g==:mN6tG0Qcf6/54g/FC/Mklk0c/zIiiOBcWP4STPh/Afo=', 'Patron', 'İlk arabanızın markası nedir?', 'iCoNKSmjh0VVRQ91oKWcoA==:j+PvOg+lw4x84pP2uiz7tDlJ0DIbqOsXO78qv/PpdmI=', 1, '2026-12-30 22:03:14');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `musteriler`
--

CREATE TABLE `musteriler` (
  `Id` int(11) NOT NULL,
  `AdSoyad` varchar(100) NOT NULL,
  `Telefon` varchar(15) NOT NULL,
  `Notlar` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

--
-- Tablo döküm verisi `musteriler`
--

INSERT INTO `musteriler` (`Id`, `AdSoyad`, `Telefon`, `Notlar`) VALUES
(1, 'Didem Yıldız', '05074751123', 'Honda civic 2010 model baskı balata ve disk değişimi');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `randevular`
--

CREATE TABLE `randevular` (
  `Id` int(11) NOT NULL,
  `AracId` int(11) NOT NULL,
  `HizmetId` int(11) NOT NULL,
  `RandevuTarihi` datetime NOT NULL,
  `Durum` enum('Bekliyor','Islemde','Tamamlandi','Iptal') DEFAULT 'Bekliyor',
  `SikayetAciklama` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

--
-- Tablo döküm verisi `randevular`
--

INSERT INTO `randevular` (`Id`, `AracId`, `HizmetId`, `RandevuTarihi`, `Durum`, `SikayetAciklama`) VALUES
(1, 1, 2, '2026-12-30 09:00:00', 'Bekliyor', NULL);

--
-- Dökümü yapılmış tablolar için indeksler
--

--
-- Tablo için indeksler `araclar`
--
ALTER TABLE `araclar`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `Plaka` (`Plaka`),
  ADD KEY `MusteriId` (`MusteriId`);

--
-- Tablo için indeksler `hizmetler`
--
ALTER TABLE `hizmetler`
  ADD PRIMARY KEY (`Id`);

--
-- Tablo için indeksler `kullanicilar`
--
ALTER TABLE `kullanicilar`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `KullaniciAdi` (`KullaniciAdi`);

--
-- Tablo için indeksler `musteriler`
--
ALTER TABLE `musteriler`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `Telefon` (`Telefon`);

--
-- Tablo için indeksler `randevular`
--
ALTER TABLE `randevular`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `AracId` (`AracId`),
  ADD KEY `HizmetId` (`HizmetId`);

--
-- Dökümü yapılmış tablolar için AUTO_INCREMENT değeri
--

--
-- Tablo için AUTO_INCREMENT değeri `araclar`
--
ALTER TABLE `araclar`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Tablo için AUTO_INCREMENT değeri `hizmetler`
--
ALTER TABLE `hizmetler`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Tablo için AUTO_INCREMENT değeri `kullanicilar`
--
ALTER TABLE `kullanicilar`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Tablo için AUTO_INCREMENT değeri `musteriler`
--
ALTER TABLE `musteriler`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Tablo için AUTO_INCREMENT değeri `randevular`
--
ALTER TABLE `randevular`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Dökümü yapılmış tablolar için kısıtlamalar
--

--
-- Tablo kısıtlamaları `araclar`
--
ALTER TABLE `araclar`
  ADD CONSTRAINT `araclar_ibfk_1` FOREIGN KEY (`MusteriId`) REFERENCES `musteriler` (`Id`) ON DELETE CASCADE;

--
-- Tablo kısıtlamaları `randevular`
--
ALTER TABLE `randevular`
  ADD CONSTRAINT `randevular_ibfk_1` FOREIGN KEY (`AracId`) REFERENCES `araclar` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `randevular_ibfk_2` FOREIGN KEY (`HizmetId`) REFERENCES `hizmetler` (`Id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
