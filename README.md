<p align="center">
  <a href="https://www.piloterr.com?utm_source=github&amp;utm_medium=referral&amp;utm_campaign=autodoc-scraper"><img src="images/banner.png" alt="Autodoc Scraper API by Piloterr – scrape Autodoc data as JSON" width="100%"></a>
</p>

# Autodoc Scraper API

[![Discord](https://img.shields.io/badge/Discord-Join%20the%20community-5865F2?logo=discord&logoColor=white)](https://discord.gg/CFj3ph8aHU) [![Get API key](https://img.shields.io/badge/Piloterr-Get%20a%20free%20API%20key-111827)](https://app.piloterr.com/register?utm_source=github&utm_medium=referral&utm_campaign=autodoc-scraper) [![API docs](https://img.shields.io/badge/Docs-OpenAPI-0EA5E9)](https://app.piloterr.com/openapi) [![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

The **Piloterr Autodoc Scraper API** lets you extract public data from Autodoc as **clean, structured JSON** — no proxies, headless browsers or HTML parsing to maintain. Endpoints available in production:

- **Autodoc Product API** — Get an Autodoc car part from its product page URL: price, EAN, specifications, OEM numbers, images and compatible vehicle makers, for catalog data.
- **Autodoc Product Related API** — Vehicle model lines that fit one maker of an Autodoc spare part, with model id and build dates, from the product URL and its compatibility row.
- **Autodoc Search API** — Search Autodoc car parts by keyword or search URL and get product cards with prices, discounts, references and pagination, for price monitoring.

Use it for price monitoring, assortment tracking, competitor analysis, product research or catalog enrichment.

| Endpoint | Path | Credits | What you get |
|---|---|---|---|
| [Autodoc Product API](#autodoc-product-api) | `/v2/autodoc/product` | 200 | Get an Autodoc car part from its product page URL |
| [Autodoc Product Related API](#autodoc-product-related-api) | `/v2/autodoc/product/related` | 200 | Vehicle model lines that fit one maker of an Autodoc spare part, with model id and build dates, from the product URL and its compatibility row. |
| [Autodoc Search API](#autodoc-search-api) | `/v2/autodoc/search` | 200 | Search Autodoc car parts by keyword or search URL and get product cards with prices, discounts, references and pagination, for price monitoring. |

## Table of contents

- [How it works](#how-it-works)
- [Autodoc Product API](#autodoc-product-api)
- [Autodoc Product Related API](#autodoc-product-related-api)
- [Autodoc Search API](#autodoc-search-api)
- [Code examples in other languages](#code-examples-in-other-languages)
- [Practical use cases](#practical-use-cases)
- [Why Piloterr?](#why-piloterr)
- [FAQ](#faq)
- [Official SDKs](#official-sdks)
- [Related scrapers](#related-scrapers)
- [Support](#support)

## How it works

1. **Create a free Piloterr account** and copy your API key from the [dashboard](https://app.piloterr.com/register?utm_source=github&utm_medium=referral&utm_campaign=autodoc-scraper).
2. **Send a `GET` (or `POST`) request** to `https://api.piloterr.com/v2/...` with the header `x-api-key: YOUR_API_KEY`.
3. **Receive structured JSON** — Piloterr handles rendering, proxies, retries and parsing.

```bash
export PILOTERR_API_KEY="your-api-key"
pip install requests        # Python
# TypeScript: Node.js 18+ (native fetch), run with `npx tsx file.ts`
```

> Every endpoint accepts both `GET` (query string) and `POST` (JSON body with the same fields).

## Autodoc Product API

Get an Autodoc car part from its product page URL: price, EAN, specifications, OEM numbers, images and compatible vehicle makers, for catalog data.

`GET | POST https://api.piloterr.com/v2/autodoc/product` · **200 credits per request** · [Full reference](https://app.piloterr.com/openapi)

### Request parameters

| Parameter | Type | Required | Description |
|---|---|---|---|
| `query` | string | ✅ | URL of a product page on a supported Autodoc shop, such as auto-doc.fr or autodoc.de. A path without a host is read on autodoc.de. |

### Python example

```python
import json
import os
import requests

response = requests.get(
    "https://api.piloterr.com/v2/autodoc/product",
    headers={"x-api-key": os.environ["PILOTERR_API_KEY"]},
    params={
        "query": "https://www.auto-doc.fr/ridex/7999541",
    },
    timeout=120,
)
response.raise_for_status()
data = response.json()

print(json.dumps(data, indent=2, ensure_ascii=False)[:2000])
```

### TypeScript example

```typescript
type AutodocProduct = {
  ean?: string;
  name?: string;
  price?: number;
  images?: string[];
  rating?: number;
  seller?: string;
  brand_no?: number;
  currency?: string;
  features?: string[];
  subtitle?: string;
  reference?: string;
  seller_id?: number;
  generic_id?: number;
  product_id?: number;
  breadcrumbs?: {
    url?: string;
    name?: string;
  }[];
  oem_numbers?: {
    url?: string;
    label?: string;
  }[];
  product_url?: string;
  seo_summary?: {
    renault?: string;
  };
  availability?: string;
  generic_name?: string;
  goods_ending?: number;
  compatibility?: {
    cars?: {
      fetch?: Record<string, unknown>;
      maker?: string;
      maker_id?: number;
      vehicle_type?: string;
    }[];
    trucks?: unknown[];
  };
  has_360_photo?: boolean;
  reviews_count?: number;
  specifications?: {
    etat?: string;
    hauteur?: string;
    perfore?: string;
    surface?: string;
    diametre?: string;
    materiel?: string;
    fabricant?: string;
    traitement?: string;
    numero_de_ean?: string;
    nombre_de_trous?: string;
    numero_d_article?: string;
    annee_a_partir_de?: string;
    cote_d_assemblage?: string;
    cercle_de_percage_ø?: string;
    diametre_du_centrage?: string;
    type_de_disque_de_frein?: string;
    epaisseur_du_disque_de_frein?: string;
    diametre_d_alesage_du_boulon_de_roue?: string;
    article_complementaire_info_complementaire_2?: string;
  };
  [key: string]: unknown;
};

const params = new URLSearchParams({
  "query": "https://www.auto-doc.fr/ridex/7999541",
});

const response = await fetch(`https://api.piloterr.com/v2/autodoc/product?${params}`, {
  headers: { "x-api-key": process.env.PILOTERR_API_KEY! },
});
if (!response.ok) throw new Error(`Piloterr error ${response.status}: ${await response.text()}`);

const data = (await response.json()) as AutodocProduct;

console.log(JSON.stringify(data, null, 2).slice(0, 2000));
```

<details>
<summary><b>POST variant</b></summary>

```http
POST https://api.piloterr.com/v2/autodoc/product
x-api-key: YOUR_API_KEY
Content-Type: application/json

{"query": "https://www.auto-doc.fr/ridex/7999541"}
```
</details>

### Output example

Example response from the API reference, abridged — real values depend on the page you scrape.

```json
{
  "ean": "4059191318797",
  "name": "RIDEX 82B0696 Disque de frein",
  "price": 17.49,
  "images": [
    "https://media.autodoc.de/360_photos/7999541/preview.jpg",
    "https://cdn.autodoc.de/thumb?id=7999541&m=1&n=0&lng=fr&rev=94078141"
  ],
  "rating": 9.56,
  "seller": "example",
  "brand_no": 100015,
  "currency": "EUR",
  "features": [
    "Disques de frein standard conditionnés dans un emballage huilé",
    "Matériel : fonte GG20"
  ],
  "subtitle": "Essieu avant, 238x8mm, 4/6x100, Plein, Fonte",
  "reference": "82B0696",
  "seller_id": 485,
  "generic_id": 82,
  "product_id": 7999541,
  "breadcrumbs": [
    {
      "url": "https://www.auto-doc.fr/#parts",
      "name": "Pièces auto magasin en ligne"
    },
    {
      "url": "https://www.auto-doc.fr/pieces-detachees",
      "name": "Catalogue de pièces"
    }
  ],
  "oem_numbers": [
    {
      "url": "https://www.auto-doc.fr/pieces-detachees/oem/7701204285",
      "label": "OE 77 01 204 285 — RENAULT"
    },
    {
      "url": "https://www.auto-doc.fr/pieces-detachees/oem/7700716947",
      "label": "OE 77 00 716 947 — RENAULT"
    }
  ],
  "product_url": "https://www.auto-doc.fr/ridex/7999541",
  "seo_summary": {
    "renault": "Twingo I Van"
  },
  "availability": "En stock",
  "generic_name": "Disque de frein",
  "goods_ending": 432,
  "compatibility": {
    "cars": [
      {
        "fetch": {},
        "maker": "RENAULT",
        "maker_id": 93,
        "vehicle_type": "pkw"
      }
    ],
    "trucks": []
  },
  "has_360_photo": true,
  "reviews_count": 36,
  "specifications": {
    "etat": "Neuf",
    "hauteur": "41",
    "perfore": "non",
    "surface": "nu / non protégé / non plastifié",
    "diametre": "238",
    "materiel": "Fonte",
    "fabricant": "RIDEX",
    "traitement": "non-traité",
    "numero_de_ean": "4059191318797",
    "nombre_de_trous": "4 / 6",
    "numero_d_article": "82B0696",
    "annee_a_partir_de": "Cette caractéristique varie en fonction du modèle de voiture.",
    "cote_d_assemblage": "Essieu avant",
    "cercle_de_percage_ø": "100",
    "diametre_du_centrage": "61,1",
    "type_de_disque_de_frein": "Plein",
    "epaisseur_du_disque_de_frein": "8",
    "diametre_d_alesage_du_boulon_de_roue": "13",
    "article_complementaire_info_complementaire_2": "sans vis / boulons"
  }
}
```

### Response fields

| Field | Type | Description |
|---|---|---|
| `ean` | string | EAN barcode of the part. |
| `name` | string | Brand, reference and part type. |
| `price` | number | Current selling price. |
| `images` | string[] | Image URLs of the part. |
| `rating` | number | Customer rating, out of 10. |
| `seller` | string | Name of the seller. |
| `brand_no` | integer | Autodoc id of the brand. |
| `currency` | string | Currency code of the prices. |
| `features` | string[] | Selling points listed on the page. |
| `subtitle` | string | Main technical details in one line. |
| `reference` | string | Manufacturer reference of the part. |
| `seller_id` | integer | Autodoc id of the seller. |
| `generic_id` | integer | Autodoc id of the part type. |
| `product_id` | integer | Autodoc article id of the part. |
| `breadcrumbs[]` | object[] | Category path, each with a name and a URL. |
| `breadcrumbs[].url` | string |  |
| `breadcrumbs[].name` | string |  |
| `oem_numbers[]` | object[] | Original manufacturer references, each with a label and a URL. |
| `oem_numbers[].url` | string |  |
| `oem_numbers[].label` | string |  |
| `product_url` | string | URL of the product page. |
| `seo_summary` | object | Text summary of the fitment published on the page, as key and value pairs. |
| `seo_summary.renault` | string |  |
| `availability` | string | Stock label shown by the shop. |
| `generic_name` | string | Name of the part type, such as brake disc. |

## Autodoc Product Related API

Vehicle model lines that fit one maker of an Autodoc spare part, with model id and build dates, from the product URL and its compatibility row.

`GET | POST https://api.piloterr.com/v2/autodoc/product/related` · **200 credits per request** · [Full reference](https://app.piloterr.com/openapi)

### Request parameters

| Parameter | Type | Required | Description |
|---|---|---|---|
| `query` | string | ✅ | Product page URL on an Autodoc shop, the same URL as the Autodoc Product endpoint. An https URL on any Autodoc shop (auto-doc.fr, autodoc.de, autodoc.co.uk and the other country sites) works; a bare article path is read … |
| `maker_id` | number | ✅ | TecDoc id of the maker, taken from one compatibility row of the Product response, compatibility.cars[] for passenger cars or compatibility.trucks[] for commercial vehicles. The fetch params of that row carry the value. |
| `vehicle_type` | string | ✅ | Side of the compatibility block the maker comes from: pkw for passenger cars, lkw for commercial vehicles. It must match the row the maker_id was taken from; any other value returns 400. |
| `maker_name` | string | ✅ | Maker label of the same compatibility row, exactly as the Product response shows it. It is used to strip the brand from the beginning of each vehicle line. |
| `product_id` | number | ✅ | Article id of the product, an integer from the Product response or from the end of the URL path, such as 7999541 for the example product. |

### Python example

```python
import json
import os
import requests

response = requests.get(
    "https://api.piloterr.com/v2/autodoc/product/related",
    headers={"x-api-key": os.environ["PILOTERR_API_KEY"]},
    params={
        "query": "https://www.auto-doc.fr/ridex/7999541",
        "maker_id": "93",
        "vehicle_type": "pkw",
        "maker_name": "RENAULT",
        "product_id": "7999541",
    },
    timeout=120,
)
response.raise_for_status()
data = response.json()

print(json.dumps(data, indent=2, ensure_ascii=False)[:2000])
```

### TypeScript example

```typescript
type AutodocProductRelated = {
  models?: string[];
  maker_id?: number;
  vehicles?: {
    raw?: string;
    brand?: string;
    model?: string;
    end_date?: string;
    model_id?: number;
    start_date?: string;
  }[];
  product_id?: number;
  product_url?: string;
  vehicle_type?: string;
};

const params = new URLSearchParams({
  "query": "https://www.auto-doc.fr/ridex/7999541",
  "maker_id": "93",
  "vehicle_type": "pkw",
  "maker_name": "RENAULT",
  "product_id": "7999541",
});

const response = await fetch(`https://api.piloterr.com/v2/autodoc/product/related?${params}`, {
  headers: { "x-api-key": process.env.PILOTERR_API_KEY! },
});
if (!response.ok) throw new Error(`Piloterr error ${response.status}: ${await response.text()}`);

const data = (await response.json()) as AutodocProductRelated;

console.log(JSON.stringify(data, null, 2).slice(0, 2000));
```

<details>
<summary><b>POST variant</b></summary>

```http
POST https://api.piloterr.com/v2/autodoc/product/related
x-api-key: YOUR_API_KEY
Content-Type: application/json

{"query": "https://www.auto-doc.fr/ridex/7999541", "maker_id": "93", "vehicle_type": "pkw", "maker_name": "RENAULT", "product_id": "7999541"}
```
</details>

### Output example

Example response from the API reference, abridged — real values depend on the page you scrape.

```json
{
  "models": [
    "RENAULT Rapid (F40, G40) (Année de construction 07.1985 - 11.2001)",
    "RENAULT Clio I 3/5 portes (Année de construction 05.1990 - 09.1998)"
  ],
  "maker_id": 93,
  "vehicles": [
    {
      "raw": "RENAULT Rapid (F40, G40) (Année de construction 07.1985 - 11.2001)",
      "brand": "RENAULT",
      "model": "Rapid (F40, G40) (Année de construction 07.1985 - 11.2001)",
      "end_date": "11.2001",
      "model_id": 17,
      "start_date": "07.1985"
    },
    {
      "raw": "RENAULT Clio I 3/5 portes (Année de construction 05.1990 - 09.1998)",
      "brand": "RENAULT",
      "model": "Clio I 3/5 portes (Année de construction 05.1990 - 09.1998)",
      "end_date": "09.1998",
      "model_id": 21,
      "start_date": "05.1990"
    }
  ],
  "product_id": 7999541,
  "product_url": "https://www.auto-doc.fr/ridex/7999541",
  "vehicle_type": "pkw"
}
```

### Response fields

| Field | Type | Description |
|---|---|---|
| `models` | string[] | Vehicle lines of the maker for this product, exactly as the shop prints them, in the language of that shop. |
| `maker_id` | integer | TecDoc id of the maker, the value sent in the request. |
| `vehicles[]` | object[] | The same lines, split: each entry carries raw, brand, model, start_date and end_date in MM.YYYY, and model_id when the shop publishes one. |
| `vehicles[].raw` | string |  |
| `vehicles[].brand` | string |  |
| `vehicles[].model` | string |  |
| `vehicles[].end_date` | string |  |
| `vehicles[].model_id` | integer |  |
| `vehicles[].start_date` | string |  |
| `product_id` | integer | Article id of the product, the value sent in the request. |
| `product_url` | string | Product page URL the answer was read from. |
| `vehicle_type` | string | Side of the compatibility block: pkw for passenger cars, lkw for commercial vehicles. |

## Autodoc Search API

Search Autodoc car parts by keyword or search URL and get product cards with prices, discounts, references and pagination, for price monitoring.

`GET | POST https://api.piloterr.com/v2/autodoc/search` · **200 credits per request** · [Full reference](https://app.piloterr.com/openapi)

### Request parameters

| Parameter | Type | Required | Description |
|---|---|---|---|
| `query` | string | ✅ | A keyword, a search URL of a supported Autodoc shop, or a path such as search?keyword=frein. |
| `domain` | string | — | Shop host without https:// or www., used when query is not a full URL. Defaults to auto-doc.fr. |

### Python example

```python
import json
import os
import requests

response = requests.get(
    "https://api.piloterr.com/v2/autodoc/search",
    headers={"x-api-key": os.environ["PILOTERR_API_KEY"]},
    params={
        "query": "https://www.auto-doc.fr/search?keyword=frein",
    },
    timeout=120,
)
response.raise_for_status()
data = response.json()

print(json.dumps(data, indent=2, ensure_ascii=False)[:2000])
```

### TypeScript example

```typescript
type AutodocSearch = {
  results?: {
    name?: string;
    price?: number;
    seller?: string;
    brand_no?: string;
    discount?: number;
    "360_photo"?: string;
    reference?: string;
    seller_id?: number;
    product_id?: number;
    product_url?: string;
    availability?: string;
    generic_name?: string;
    product_image?: string;
    reviews_count?: number;
    original_price?: number;
  }[];
  pagination?: {
    next?: string;
    page?: number;
    per_page?: number;
    total_pages?: number;
    total_results?: unknown;
  };
};

const params = new URLSearchParams({
  "query": "https://www.auto-doc.fr/search?keyword=frein",
});

const response = await fetch(`https://api.piloterr.com/v2/autodoc/search?${params}`, {
  headers: { "x-api-key": process.env.PILOTERR_API_KEY! },
});
if (!response.ok) throw new Error(`Piloterr error ${response.status}: ${await response.text()}`);

const data = (await response.json()) as AutodocSearch;

console.log(JSON.stringify(data, null, 2).slice(0, 2000));
```

<details>
<summary><b>POST variant</b></summary>

```http
POST https://api.piloterr.com/v2/autodoc/search
x-api-key: YOUR_API_KEY
Content-Type: application/json

{"query": "https://www.auto-doc.fr/search?keyword=frein"}
```
</details>

### Output example

Example response from the API reference, abridged — real values depend on the page you scrape.

```json
{
  "results": [
    {
      "name": "RIDEX Étrier de frein Essieu avant gauche, Essieu avant, Fonte, 162 mm, sans fixation",
      "price": 42.99,
      "seller": "example",
      "brand_no": "100015",
      "discount": 42,
      "360_photo": "https://media.autodoc.de/360_photos/8381120",
      "reference": "78B0410",
      "seller_id": 485,
      "product_id": 8381120,
      "product_url": "https://www.auto-doc.fr/ridex/8381120",
      "availability": "En stock",
      "generic_name": "Étrier de frein",
      "product_image": "https://media.autodoc.de/360_photos/8381120/preview.jpg",
      "reviews_count": 10,
      "original_price": 74.2
    },
    {
      "name": "RIDEX Étrier de frein Essieu avant gauche, Essieu avant, Fonte grise, 134 mm, sans fixation",
      "price": 36.99,
      "seller": "example",
      "brand_no": "100015",
      "discount": 47,
      "360_photo": "https://media.autodoc.de/360_photos/8099284",
      "reference": "78B0328",
      "seller_id": 485,
      "product_id": 8099284,
      "product_url": "https://www.auto-doc.fr/ridex/8099284",
      "availability": "En stock",
      "generic_name": "Étrier de frein",
      "product_image": "https://media.autodoc.de/360_photos/8099284/preview.jpg",
      "reviews_count": 18,
      "original_price": 70.3
    }
  ],
  "pagination": {
    "next": "https://www.auto-doc.fr/search?keyword=frein&page=2",
    "page": 1,
    "per_page": 4,
    "total_pages": 5,
    "total_results": null
  }
}
```

### Response fields

| Field | Type | Description |
|---|---|---|
| `results[]` | object[] | Product cards: name, reference, product_id, product_url, price, original_price, discount, availability, seller, images and review count. |
| `results[].name` | string |  |
| `results[].price` | number |  |
| `results[].seller` | string |  |
| `results[].brand_no` | string |  |
| `results[].discount` | integer |  |
| `results[].360_photo` | string |  |
| `results[].reference` | string |  |
| `results[].seller_id` | integer |  |
| `results[].product_id` | integer |  |
| `results[].product_url` | string |  |
| `results[].availability` | string |  |
| `results[].generic_name` | string |  |
| `results[].product_image` | string |  |
| `results[].reviews_count` | integer |  |
| `results[].original_price` | number |  |
| `pagination` | object | Current page, cards on the page, total_pages, total_results (null) and URL of the next page. |
| `pagination.next` | string |  |
| `pagination.page` | integer |  |
| `pagination.per_page` | integer |  |
| `pagination.total_pages` | integer |  |
| `pagination.total_results` | null |  |

## Code examples in other languages

Ready-to-run examples live in the [`examples/`](examples) folder. Each one reads your key from the `PILOTERR_API_KEY` environment variable.

| Language | Product | Product Related | Search |
|---|---|---|---|
| cURL (Bash) | [`product`](examples/curl/product.sh) | [`product-related`](examples/curl/product_related.sh) | [`search`](examples/curl/search.sh) |
| PHP | [`product`](examples/php/product.php) | [`product-related`](examples/php/product_related.php) | [`search`](examples/php/search.php) |
| C# | [`product`](examples/csharp/Product.cs) | [`product-related`](examples/csharp/ProductRelated.cs) | [`search`](examples/csharp/Search.cs) |
| Go | [`product`](examples/go/product.go) | [`product-related`](examples/go/product_related.go) | [`search`](examples/go/search.go) |
| Java | [`product`](examples/java/ProductExample.java) | [`product-related`](examples/java/ProductRelatedExample.java) | [`search`](examples/java/SearchExample.java) |
| Ruby | [`product`](examples/ruby/product.rb) | [`product-related`](examples/ruby/product_related.rb) | [`search`](examples/ruby/search.rb) |
| Node.js | [`product`](examples/nodejs/product.mjs) | [`product-related`](examples/nodejs/product_related.mjs) | [`search`](examples/nodejs/search.mjs) |

## Practical use cases

- **Price monitoring** — Track prices, promotions and availability over time to react to competitors.
- **Assortment & catalog tracking** — Follow new products, delisted items and category changes.
- **Competitor analysis** — Benchmark ranges, brands and positioning across retailers.
- **Product research** — Spot best-sellers and trends from search results.
- **Catalog enrichment** — Pull titles, images and attributes into your PIM or marketplace listings.

## Why Piloterr?

- **No infrastructure** — no proxies, headless browsers or CAPTCHA solving to run yourself.
- **Structured JSON** — stable, documented fields instead of brittle HTML selectors.
- **Pay per request** — transparent credit cost per endpoint, failed requests are retried for you.
- **One API key, hundreds of sources** — Autodoc plus many other e-commerce, search and company data endpoints in the [Piloterr library](https://www.piloterr.com/library?utm_source=github&utm_medium=referral&utm_campaign=autodoc-scraper).
- **Any language** — plain HTTPS + JSON, with examples for Python, TypeScript, cURL, PHP, C#, Go, Java, Ruby and Node.js.
- **Run it over a list** — [Piloterr Dataflow](https://github.com/piloterr/dataflow) calls this API for every row of a CSV or a list, once or on a schedule, and returns the results as a file, an alert or a webhook.

## FAQ

### Is it legal to scrape Autodoc?

Collecting publicly available data is generally allowed in many jurisdictions, but rules depend on your country, the data you collect and how you use it. Avoid personal data unless you have a lawful basis, respect the website's terms where they apply, and get legal advice for your specific use case. This is not legal advice.

### Do I need proxies or a headless browser?

No. Piloterr handles rendering, proxy rotation and retries on its side. You only send an HTTPS request with your `x-api-key` header and receive JSON.

### How much does a request cost?

Credits per call: `/v2/autodoc/product` **200**, `/v2/autodoc/product/related` **200**, `/v2/autodoc/search` **200**. See the [Piloterr website](https://www.piloterr.com?utm_source=github&utm_medium=referral&utm_campaign=autodoc-scraper) for plans.

### What data does the Autodoc API return?

Each endpoint returns structured JSON: **Autodoc Product** — `ean`, `name`, `price`, `images`, `rating`, `seller`; **Autodoc Product Related** — `models`, `maker_id`, `vehicles[]`, `vehicles[].raw`, `vehicles[].brand`, `vehicles[].model`; **Autodoc Search** — `results[]`, `results[].name`, `results[].price`, `results[].seller`, `results[].brand_no`, `results[].discount`.

### Can I target a specific country or language?

Yes, use `domain` — see the parameter tables above for accepted values.

### Which languages are supported?

Any language that can make an HTTP request. This README shows Python and TypeScript; the [`examples/`](examples) folder contains cURL, PHP, C#, Go, Java, Ruby and Node.js.

## Official SDKs

Use Piloterr from your own language with a typed client:

| SDK | Package | Install |
| --- | --- | --- |
| Node.js | [`@piloterr/sdk`](https://www.npmjs.com/package/@piloterr/sdk) | `npm install @piloterr/sdk` |
| Python | [`piloterr`](https://pypi.org/project/piloterr/) | `pip install piloterr` |
| Go | [`piloterr-go`](https://pkg.go.dev/github.com/piloterr/piloterr-go) | `go get github.com/piloterr/piloterr-go` |
| .NET | [`Piloterr`](https://www.nuget.org/packages/Piloterr) | `dotnet add package Piloterr` |
| Ruby | [`piloterr`](https://rubygems.org/gems/piloterr) | `gem install piloterr` |
| PHP | [`piloterr/sdk`](https://packagist.org/packages/piloterr/sdk) | `composer require piloterr/sdk` |
| Java | [`piloterr-java`](https://github.com/piloterr/piloterr-java) | build from source, see its README |
| CLI | [`@piloterr/cli`](https://www.npmjs.com/package/@piloterr/cli) | `npm install -g @piloterr/cli` |
| MCP server | [`@piloterr/mcp`](https://www.npmjs.com/package/@piloterr/mcp) | `npx -y @piloterr/mcp` |

## Related scrapers

- [About You Scraper API](https://github.com/piloterr/aboutyou-scraper)
- [Action Scraper API](https://github.com/piloterr/action-scraper)
- [Adidas Scraper API](https://github.com/piloterr/adidas-scraper)
- [Aeromotors Scraper API](https://github.com/piloterr/aeromotors-scraper)
- [Aldi Scraper API](https://github.com/piloterr/aldi-scraper)
- [Alibaba Scraper API](https://github.com/piloterr/alibaba-scraper)
- [All Piloterr scrapers on GitHub](https://github.com/piloterr)

## Support

- 💬 Join the [Piloterr Discord](https://discord.gg/CFj3ph8aHU) to ask questions and share what you build.
- 📚 Browse the [API reference (OpenAPI)](https://app.piloterr.com/openapi) and the [Piloterr library](https://www.piloterr.com/library?utm_source=github&utm_medium=referral&utm_campaign=autodoc-scraper).
- 🔑 [Get your API key](https://app.piloterr.com/register?utm_source=github&utm_medium=referral&utm_campaign=autodoc-scraper).

---

<p align="center">
  <a href="https://www.piloterr.com?utm_source=github&amp;utm_medium=referral&amp;utm_campaign=autodoc-scraper">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="images/logo-dark.svg">
      <img src="images/logo.svg" alt="Piloterr" height="32">
    </picture>
  </a>
  <br>
  <sub>Built by <a href="https://www.piloterr.com?utm_source=github&amp;utm_medium=referral&amp;utm_campaign=autodoc-scraper">Piloterr</a> — web scraping APIs for e-commerce, search, real estate and more, one API key.</sub>
</p>

<sub>Autodoc is a trademark of its respective owner. This repository is not affiliated with or endorsed by Autodoc. Examples are released under the MIT license.</sub>
