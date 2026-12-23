# КТ-1. 

Запросы к WeatherAPI.com
Оба запроса отправлены на `https://api.weatherapi.com/v1/current.json`.

| Запрос | Статус | Content-Type | Данные из ответа |
|---|---|---|---|
| GET с `q=Moscow` | 200 OK | application/json | Москва, 0,6 °C |
| POST с `q=bulk` | 200 OK | application/json | Москва, 0,6 °C и Казань, −8,9 °C |
