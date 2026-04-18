# ── Estágio 1: compilar ──────────────────────────────────────────────────────
FROM eclipse-temurin:17-jdk AS build
WORKDIR /app

COPY lib/ lib/
COPY src/ src/

RUN mkdir -p bin && \
    javac -cp "lib/*" -d bin \
      src/util/ConnectionFactory.java \
      src/model/Categoria.java \
      src/model/Produto.java \
      src/dao/CategoriaDAO.java \
      src/dao/ProdutoDAO.java \
      src/api/ApiProduto.java

# ── Estágio 2: imagem final (só JRE, mais leve) ───────────────────────────────
FROM eclipse-temurin:17-jre
WORKDIR /app

COPY --from=build /app/bin bin/
COPY lib/ lib/

EXPOSE 4567

CMD ["java", "-cp", "bin:lib/*", "api.ApiProduto"]
