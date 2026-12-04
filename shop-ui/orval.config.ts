import { defineConfig } from "orval";

export default defineConfig({
  api: {
    input: {
      // Можно указать URL запущенного бэкенда или локальный путь к скачанному swagger.json
      target: "http://localhost:5149/openapi/v1.json",
    },
    output: {
      mode: "tags-split", // Разбиение файлов по контроллерам (тегам Swagger)
      target: "src/api/generated", // Папка для сгенерированных хуков
      schemas: "src/api/model", // Папка для DTO (ClientDto, ShopDto, GoodDto)
      client: "react-query", // Генерация хуков для @tanstack/react-query
      httpClient: "axios",
      override: {
        mutator: {
          path: "./src/api/axios-instance.ts",
          name: "customInstance",
        },
      },
    },
  },
});
