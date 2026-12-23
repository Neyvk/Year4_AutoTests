# КТ-6. Интеграционное тестирование снизу вверх

КТ6 показывает движение снизу вверх на настоящих репозиториях:

1. `Stage1_RealRepositories_CatalogAndBasketWork` — настоящие `EfRepository` проверяются отдельно.
2. `Stage2_RealRepositoriesWithService_CatalogBasketAndOrderWork` — к тем же репозиториям подключается `OrderService`.

```powershell
dotnet test KT6.BottomUp
```

## Результаты
![alt text](image.png)
