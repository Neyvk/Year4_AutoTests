# КТ-4. Интеграционное тестирование «большого взрыва» на основе eShopOnWeb

За основу взят репозиторий [dotnet-architecture/eShopOnWeb](https://github.com/dotnet-architecture/eShopOnWeb).
тесты находятся в /eShopOnWeb/tests/BigBangIntegrationTests

## Что проверяет тест

Все части соединяются сразу перед интеграционной проверкой.

1. `EfRepository<CatalogItem>` сохраняет товар каталога.
2. `EfRepository<Basket>` сохраняет корзину покупателя.
3. `OrderService` получает корзину и товары каталога.
4. `OrderService` превращает элементы корзины в позиции заказа.
5. `EfRepository<Order>` сохраняет заказ.
6. Проверяются покупатель, позиция товара и итоговая сумма.

Отдельно проверяется ошибка оформления пустой корзины.

```powershell
dotnet test eShopOnWeb/tests/BigBangIntegrationTests/BigBangIntegrationTests.csproj --filter FullyQualifiedName~EshopCheckoutBigBangTests
```

Ожидаемый результат — два пройденных теста. Такой тест соответствует методу «большого взрыва», потому что каталог, корзина, сервис оформления заказа и хранилище проверяются как единая цепочка. Если проверка падает, источник ошибки может находиться в любом подключённом уровне.

![alt text](image.png)
