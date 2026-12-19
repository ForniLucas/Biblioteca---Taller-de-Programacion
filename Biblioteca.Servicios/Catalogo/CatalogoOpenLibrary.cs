using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using Biblioteca.Dominio;
using Newtonsoft.Json.Linq;
using Serilog;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// Catálogo de Open Library (openlibrary.org).
    /// </summary>

    public class CatalogoOpenLibrary : ICatalogoLibro
    {
        private readonly string APIcontext = "https://openlibrary.org/search.json";


        /// <inheritdoc/>
        public List<LibroCatalogo> BuscarEnCatalogoPorNombre(string texto)
        {
            return Buscar("title=" + Uri.EscapeDataString(texto));
        }


        /// <inheritdoc/>
        public List<LibroCatalogo> BuscarEnCatalogoPorISBN(string texto)
        {
            return Buscar("isbn=" + Uri.EscapeDataString(texto));
        }


        /// <inheritdoc/>
        public List<LibroCatalogo> BuscarEnCatalogoPorAutor(string texto)
        {
            return Buscar("author=" + Uri.EscapeDataString(texto));
        }


        /// <inheritdoc/>
        public LibroCatalogo Obtener(string idCatalogo)
        {
            List<LibroCatalogo> encontrados = Buscar("q=" + Uri.EscapeDataString("key:\"/works/" + idCatalogo + "\""));
            if (encontrados.Count == 0)
            {
                throw new EntidadNoEncontradaException("Open Library no tiene el libro " + idCatalogo + ".");
            }
            return encontrados[0];
        }

        /// <summary>
        /// Consulta la búsqueda de Open Library y convierte cada resultado en un <see cref="LibroCatalogo"/>.
        /// </summary>
      
        private List<LibroCatalogo> Buscar(string filtro)
        {
            string url = APIcontext + "?" + filtro + "&fields=key,title,author_name,first_publish_year,isbn,publisher,cover_i&limit=20";
            string json;
            try
            {
                using (WebClient cliente = new WebClient())
                {
                    cliente.Encoding = Encoding.UTF8;
                    json = cliente.DownloadString(url);
                }
            }
            catch (WebException ex)
            {
                Log.Error(ex, "No se pudo consultar Open Library: {Url}", url);
                throw new CatalogoNoDisponibleException("No se pudo consultar Open Library. Revisá la conexión a internet.", ex);
            }

            JArray resultados = (JArray)JObject.Parse(json)["docs"];
            return resultados.Select(Convertir).ToList();
        }

        /// <summary>
        /// Pasa un resultado de Open Library a <see cref="LibroCatalogo"/>. 
        /// </summary>
        private static LibroCatalogo Convertir(JToken resultado)
        {
            JToken autores = resultado["author_name"];
            JToken portada = resultado["cover_i"];
            return new LibroCatalogo
            {
               
                IdCatalogo = ((string)resultado["key"]).Replace("/works/", ""),
                Titulo = (string)resultado["title"],
                Autor = autores == null ? null : string.Join(", ", autores.Values<string>()),
                Anio = (int?)resultado["first_publish_year"],
                Isbn = (string)resultado["isbn"]?.First,
                Editorial = (string)resultado["publisher"]?.First,
                Portada = portada == null ? null : "https://covers.openlibrary.org/b/id/" + portada + "-L.jpg"
            };
        }
    }
}
