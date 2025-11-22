# 🚀 TechFlow HelpDesk API  
### API RESTful em C# .NET para integração entre aplicações Desktop, Web e IA

![Status](https://img.shields.io/badge/status-active-brightgreen)
![Build](https://img.shields.io/badge/build-passing-success)
![License](https://img.shields.io/badge/license-MIT-blue)

A **TechFlow HelpDesk API** é uma solução completa para gerenciamento de chamados, usuários, técnicos, histórico de atendimento e integração com Inteligência Artificial (IA).  
Ela foi desenvolvida para funcionar como backend central para aplicações:

- 🖥 Desktop (Windows Forms / WPF)  
- 🌐 Web (ASP.NET MVC / Razor)  
- 📱 Mobile (futuro)  
- 🤖 IA (Gemini / ChatGPT)

---

## 📌 Funcionalidades Principais

- Autenticação com JWT  
- Abertura e gerenciamento de chamados  
- Atribuição automática de técnicos  
- Histórico detalhado das interações  
- Consulta de FAQ inteligente  
- Integração com IA para respostas automáticas  
- Auditoria e monitoramento  
- Suporte total para consumo via Desktop, Web e Mobile  

---

---

## ⚙ Tecnologias

| Tecnologia | Objetivo |
|-----------|----------|
| ASP.NET Core 8.0 | Estrutura principal da API |
| Entity Framework Core | ORM e migrations |
| SQL Server / Azure SQL | Banco de dados |
| JWT | Autenticação |
| Swagger | Documentação automática |
| AutoMapper | Conversão de modelos para DTOs |
| Gemini / ChatGPT API | IA integrada |
| CORS | Liberação para Desktop e Web |

---

## 🔐 Autenticação com JWT

A autenticação utiliza Email + Senha.  
Após validar, o servidor devolve um token JWT válido por 1 hora.

### Exemplo de login
```json
POST /api/auth/login
{
  "email": "usuario@empresa.com",
  "senha": "123456"
}


