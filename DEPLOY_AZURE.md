# 🚀 Deploy do Azure App Service - Instrukcja

## 📋 **Wymagania:**
- Konto Microsoft Azure (darmowe: https://azure.microsoft.com/free/)
- Visual Studio 2022 z zainstalowanym Azure SDK
- Aplikacja jest już przygotowana do deploy!

## 🔧 **Krok 1: Przygotowanie Azure**

### A) Utworzenie konta Azure:
1. Idź na https://azure.microsoft.com/free/
2. Kliknij "Zacznij za darmo"
3. Zaloguj się kontem Microsoft lub utwórz nowe
4. Wypełnij dane i potwierdź kartą (nie będzie obciążona)

### B) Utworzenie Resource Group:
1. Zaloguj się do Azure Portal (portal.azure.com)
2. Kliknij "Resource groups" → "Create"
3. Nazwa: `lottery-app-rg`
4. Region: `West Europe` (najbliżej Polski)
5. Kliknij "Review + create" → "Create"

## 🌐 **Krok 2: Utworzenie App Service**

1. W Azure Portal kliknij "Create a resource"
2. Szukaj "Web App" → Kliknij "Create"
3. Wypełnij:
   - **Resource Group:** `lottery-app-rg`
   - **Name:** `lottery-app-[twoja-nazwa]` (musi być unikalna globalnie)
   - **Runtime stack:** `.NET 9`
   - **Operating System:** `Windows`
   - **Region:** `West Europe`
   - **Pricing plan:** `F1 (Free)` ⚠️ **WAŻNE: Wybierz Free tier!**
4. Kliknij "Review + create" → "Create"

## 📦 **Krok 3: Deploy z Visual Studio**

### A) Publikacja:
1. W Visual Studio kliknij prawym na projekt → "Publish"
2. Wybierz "Azure" → "Next"
3. Wybierz "Azure App Service (Windows)" → "Next"
4. Zaloguj się do Azure konta
5. Wybierz swoją aplikację z listy
6. Kliknij "Finish"

### B) Deploy:
1. Kliknij "Publish" w oknie publikacji
2. Poczekaj na upload i deploy (2-5 minut)
3. Aplikacja otworzy się automatycznie w przeglądarce!

## 🔗 **Krok 4: Testowanie**

Twoja aplikacja będzie dostępna pod adresem:
```
https://lottery-app-[twoja-nazwa].azurewebsites.net
```

## 💰 **Darmowy limit Azure:**
- **F1 Free tier:** 60 minut CPU dziennie
- **Bandwidth:** 165 MB/dzień
- **Storage:** 1 GB
- **Perfect dla tej aplikacji!** 🎯

## 🔧 **Alternatywna metoda - CLI:**

Jeśli Visual Studio nie działa, możesz użyć Azure CLI:

```bash
# Zainstaluj Azure CLI
# Zaloguj się
az login

# Deploy
az webapp up --name lottery-app-[twoja-nazwa] --resource-group lottery-app-rg --runtime "DOTNETCORE:9.0"
```

## 🎉 **Gotowe!**

Twoja aplikacja będzie dostępna 24/7 w internecie za darmo!

### 📱 **Możesz teraz:**
- Udostępnić link znajomym
- Używać na telefonie z dowolnego miejsca
- Aplikacja działa responsywnie na wszystkich urządzeniach

## 🛠️ **Zarządzanie:**
- Logs: Azure Portal → App Service → Log stream
- Monitoring: Azure Portal → App Service → Metrics
- Restart: Azure Portal → App Service → Restart