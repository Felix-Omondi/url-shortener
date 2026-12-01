# url-shortener

A URL shortener service with custom aliases and click analytics

## Features

- Custom short codes
- Expiration dates
- Click tracking

## Tech Stack

- ASP.NET Core
- Postgres

## Architecture

`Client -> API -> Cache/DB -> Click Logging -> 302 Redirect`

## API Reference

- `POST /api/shorten` — Create a short URL.
- `GET /:shortCode` — Redirect to the Original URL and log the click.
- `GET /api/stats/:shortCode` — Retrieve click counts and analytics.
- `DELETE /api/urls/:shortCode` — Delete or deactivate a link.
