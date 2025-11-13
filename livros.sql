-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Tempo de geração: 13/11/2025 às 05:44
-- Versão do servidor: 10.4.32-MariaDB
-- Versão do PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Banco de dados: `pagesort`
--

-- --------------------------------------------------------

--
-- Estrutura para tabela `livros`
--

CREATE TABLE `livros` (
  `id` int(11) NOT NULL,
  `nome` varchar(100) DEFAULT NULL,
  `pagina` float DEFAULT NULL,
  `nota` float DEFAULT NULL,
  `descricao` varchar(200) DEFAULT NULL,
  `status` varchar(50) DEFAULT NULL,
  `imagem` varchar(255) DEFAULT NULL,
  `isAtivo` bit(1) DEFAULT b'1'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `livros`
--

INSERT INTO `livros` (`id`, `nome`, `pagina`, `nota`, `descricao`, `status`, `imagem`, `isAtivo`) VALUES
(38, 'Segundo', 0, NULL, 'asf', 'Interessado', 'img\\livros\\867fad7d-342a-4df1-ac2a-097f459cbd87.png', b'1'),
(42, 'gggg', 2, NULL, 'raf', 'Lendo', 'img\\livros\\42dc8ab0-6aa4-4de2-87e5-7a109c3d601c.png', b'1'),
(43, 'gdg', 2, NULL, 'dsarfs', 'Semanais', 'img\\livros\\201a1e93-a14f-43c7-80ac-cfaa9281bc17.png', b'1'),
(49, 'Novo Livro', 0, 10, 'Não posso procrastinar', 'Hiato', 'img\\livros\\f37a1383-ec0b-4dce-92ec-77e07483dca3.png', b'1'),
(50, 'Nada', 0, 0, 'Nada', 'Interessado', 'img\\livros\\9d5e78b2-3d74-469d-aa2d-4f8ef5213016.png', b'1'),
(51, 'wesdg', 5, 0, 'asfasfasfasf', 'Cancelado', 'img\\livros\\bcfc0724-d2d4-47bb-8f5e-5e9de867f34f.png', b'1');

--
-- Índices para tabelas despejadas
--

--
-- Índices de tabela `livros`
--
ALTER TABLE `livros`
  ADD PRIMARY KEY (`id`);

--
-- AUTO_INCREMENT para tabelas despejadas
--

--
-- AUTO_INCREMENT de tabela `livros`
--
ALTER TABLE `livros`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=52;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
