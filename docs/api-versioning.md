# API Versioning Policy

## Overview

The TMS API uses URL-segment API versioning.

Examples:

- `/api/v1/courses`
- `/api/v2/courses`

API version 1.0 is the default version when a version is not explicitly specified.

## V1 Deprecation

API V1 is deprecated and will be sunset on **2026-12-31**.

V1 responses include:

- `Deprecation: true`
- `Sunset: Thu, 31 Dec 2026 00:00:00 GMT`
- A `Link` header identifying V2 as the successor version.

## V2

API V2 is the successor to V1.

V2 uses a newer response structure:

- `data` contains the course records.
- `meta` contains pagination information.
- `links` contains navigation links.

## Migration

Clients using V1 should migrate to:

`/api/v2/courses`

Clients should update their integrations to use the V2 response structure before the V1 sunset date.

The `Deprecation`, `Sunset`, and `Link` response headers provide clients with migration information.

## Versioning Rules

New breaking API changes should be introduced through a new API version rather than changing an existing version's contract.

Existing versions should remain stable during their supported lifetime.