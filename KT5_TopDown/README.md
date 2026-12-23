# КТ-5. Интеграционное тестирование сверху вниз

КТ5 показывает один и тот же сценарий оформления заказа на двух этапах:

1. `Stage1_WithStubs_CheckoutCreatesCorrectOrder` — `OrderService` тестируется сверху вниз со stub-репозиториями.
2. `Stage2_WithRealRepositories_CheckoutCreatesCorrectOrder` — тот же сценарий выполняется с настоящими репозиториями и InMemory-базой.

```powershell
dotnet test KT5.TopDown
```

## Результаты

![alt text](image-1.png)
