package api;

import static spark.Spark.*;

import com.google.gson.Gson;

import dao.CategoriaDAO;
import dao.ProdutoDAO;
import model.Categoria;
import model.Produto;

public class ApiProduto {

    // instancia do DAO e o GSON
    private static final ProdutoDAO dao = new ProdutoDAO();
    private static final CategoriaDAO categoriaDAO = new CategoriaDAO();
    private static final Gson gson = new Gson();

    // constante para garantir que todas as respostas sejam JSON
    private static final String APPLICATION_JSON = "application/json";

    public static void main(String[] args) {

        // lê porta da variável de ambiente, se existir; caso contrário usa 4567
        String portEnv = System.getenv("PORT");
        int portNumber = 4567;
        if (portEnv != null && !portEnv.isBlank()) {
            try {
                portNumber = Integer.parseInt(portEnv);
            } catch (NumberFormatException ex) {
                System.err.println("Valor inválido em PORT, usando 4567");
            }
        }
        port(portNumber);

        // CORS preflight
        options("/*", (request, response) -> {
            String accessControlRequestHeaders = request.headers("Access-Control-Request-Headers");
            if (accessControlRequestHeaders != null) {
                response.header("Access-Control-Allow-Headers", accessControlRequestHeaders);
            }

            String accessControlRequestMethod = request.headers("Access-Control-Request-Method");
            if (accessControlRequestMethod != null) {
                response.header("Access-Control-Allow-Methods", accessControlRequestMethod);
            }

            return "OK";
        });

        // before -> cabeçalhos CORS e tipo default
        before((request, response) -> {
            response.header("Access-Control-Allow-Origin", "*");
            response.header("Access-Control-Allow-Headers", "Content-Type, Authorization, X-Requested-With, Accept");
            response.header("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
            response.type(APPLICATION_JSON);
        });

        // after -> garante application/json
        after((request, response) -> response.type(APPLICATION_JSON));

        // GET /produtos - Buscar todos
        get("/produtos", (request, response) -> gson.toJson(dao.buscarTodos()));

        // GET /produtos/buscar?nome=X   - Buscar por título (nome)
        // GET /produtos/buscar?assunto=X - Buscar por assunto (categoria)
        get("/produtos/buscar", (request, response) -> {
            String nome    = request.queryParams("nome");
            String assunto = request.queryParams("assunto");
            if (nome != null && !nome.isBlank()) {
                return gson.toJson(dao.buscarPorNome(nome));
            } else if (assunto != null && !assunto.isBlank()) {
                return gson.toJson(dao.buscarPorAssunto(assunto));
            }
            response.status(400);
            return "{\"mensagem\": \"Informe 'nome' ou 'assunto' como parâmetro de busca.\"}";
        });

        // GET /produtos/:id - Buscar por ID
        get("/produtos/:id", (request, response) -> {
            try {
                Long id = Long.parseLong(request.params(":id"));
                Produto produto = dao.buscarPorId(id);

                if (produto != null) {
                    return gson.toJson(produto);
                } else {
                    response.status(404);
                    return "{\"mensagem\": \"Produto com ID " + id + " não encontrado\"}";
                }
            } catch (NumberFormatException e) {
                response.status(400);
                return "{\"mensagem\": \"Formato de ID inválido.\"}";
            } catch (Exception e) {
                response.status(500);
                e.printStackTrace();
                return "{\"mensagem\": \"Erro interno ao buscar produto.\"}";
            }
        });

        // POST /produtos - Criar novo produto
        post("/produtos", (request, response) -> {
            try {
                Produto novoProduto = gson.fromJson(request.body(), Produto.class);
                dao.inserir(novoProduto);

                response.status(201);
                return gson.toJson(novoProduto);
            } catch (Exception e) {
                response.status(500);
                e.printStackTrace();
                return "{\"mensagem\": \"Erro ao criar produto.\"}";
            }
        });

        // PUT /produtos/:id - Atualizar produto existente
        put("/produtos/:id", (request, response) -> {
            try {
                Long id = Long.parseLong(request.params(":id"));

                if (dao.buscarPorId(id) == null) {
                    response.status(404);
                    return "{\"mensagem\": \"Produto não encontrado para atualização.\"}";
                }

                Produto produtoParaAtualizar = gson.fromJson(request.body(), Produto.class);
                produtoParaAtualizar.setId(id);

                dao.atualizar(produtoParaAtualizar);

                response.status(200);
                return gson.toJson(produtoParaAtualizar);
            } catch (NumberFormatException e) {
                response.status(400);
                return "{\"mensagem\": \"Formato de ID inválido.\"}";
            } catch (Exception e) {
                response.status(500);
                e.printStackTrace();
                return "{\"mensagem\": \"Erro ao atualizar produto.\"}";
            }
        });

        // DELETE /produtos/:id - Deletar um produto
        delete("/produtos/:id", (request, response) -> {
            try {
                Long id = Long.parseLong(request.params(":id"));

                if (dao.buscarPorId(id) == null) {
                    response.status(404);
                    return "{\"mensagem\": \"Produto não encontrado para exclusão.\"}";
                }

                dao.deletar(id);

                response.status(204);
                return "";
            } catch (NumberFormatException e) {
                response.status(400);
                return "{\"mensagem\": \"Formato de ID inválido.\"}";
            } catch (Exception e) {
                response.status(500);
                e.printStackTrace();
                return "{\"mensagem\": \"Erro ao deletar produto.\"}";
            }
        });

        // GET /categorias - Buscar todas
        get("/categorias", (request, response) -> gson.toJson(categoriaDAO.buscarTodos()));

        // GET /categorias/:id - Buscar por ID
        get("/categorias/:id", (request, response) -> {
            try {
                Long id = Long.parseLong(request.params(":id"));
                Categoria categoria = categoriaDAO.buscarPorId(id);

                if (categoria != null) {
                    return gson.toJson(categoria);
                } else {
                    response.status(404);
                    return "{\"mensagem\": \"Categoria com ID " + id + " não encontrada\"}";
                }
            } catch (NumberFormatException e) {
                response.status(400);
                return "{\"mensagem\": \"Formato de ID inválido.\"}";
            } catch (Exception e) {
                response.status(500);
                e.printStackTrace();
                return "{\"mensagem\": \"Erro ao buscar categoria.\"}";
            }
        });

        // POST /categorias - Criar nova categoria
        post("/categorias", (request, response) -> {
            try {
                Categoria novaCategoria = gson.fromJson(request.body(), Categoria.class);
                categoriaDAO.inserir(novaCategoria);

                response.status(201);
                return gson.toJson(novaCategoria);
            } catch (Exception e) {
                response.status(500);
                e.printStackTrace();
                return "{\"mensagem\": \"Erro ao criar categoria.\"}";
            }
        });

        // PUT /categorias/:id - Atualizar categoria existente
        put("/categorias/:id", (request, response) -> {
            try {
                Long id = Long.parseLong(request.params(":id"));

                if (categoriaDAO.buscarPorId(id) == null) {
                    response.status(404);
                    return "{\"mensagem\": \"Categoria não encontrada para atualização.\"}";
                }

                Categoria categoriaParaAtualizar = gson.fromJson(request.body(), Categoria.class);
                categoriaParaAtualizar.setId(id);

                categoriaDAO.atualizar(categoriaParaAtualizar);

                response.status(200);
                return gson.toJson(categoriaParaAtualizar);
            } catch (NumberFormatException e) {
                response.status(400);
                return "{\"mensagem\": \"Formato de ID inválido.\"}";
            } catch (Exception e) {
                response.status(500);
                e.printStackTrace();
                return "{\"mensagem\": \"Erro ao atualizar categoria.\"}";
            }
        });

        // DELETE /categorias/:id - Deletar uma categoria
        delete("/categorias/:id", (request, response) -> {
            try {
                Long id = Long.parseLong(request.params(":id"));

                if (categoriaDAO.buscarPorId(id) == null) {
                    response.status(404);
                    return "{\"mensagem\": \"Categoria não encontrada para exclusão.\"}";
                }

                categoriaDAO.deletar(id);

                response.status(204);
                return "";
            } catch (NumberFormatException e) {
                response.status(400);
                return "{\"mensagem\": \"Formato de ID inválido.\"}";
            } catch (Exception e) {
                // detectar violação de FK (SQLIntegrityConstraintViolationException) se possível
                Throwable cause = e.getCause();
                if (cause != null && cause instanceof java.sql.SQLIntegrityConstraintViolationException) {
                    response.status(409);
                    return "{\"mensagem\": \"Não é possível excluir uma categoria usada por produtos.\"}";
                }
                response.status(500);
                e.printStackTrace();
                return "{\"mensagem\": \"Erro ao deletar categoria.\"}";
            }
        });

        System.out.println("API de Produtos iniciada na porta " + portNumber + ". Acesse: http://localhost:" + portNumber + "/produtos");
    }
}
