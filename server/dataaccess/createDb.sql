drop schema if exists inventory cascade;
create schema if not exists inventory;
set search_path to inventory;

-- ROLES
create table user_roles
(
    id         bigserial primary key,
    publicId   uuid default gen_random_uuid() unique not null,
    name       text not null,
    created_at timestamp with time zone default now()
);

-- USERS
create table users
(
    id         bigserial primary key,
    publicId   uuid default gen_random_uuid() unique not null,
    name       text not null,
    username   text not null unique,
    email      text not null unique,
    password   text not null,
    role_id    bigint references user_roles (id) on delete set null,
    is_deleted boolean default false,
    created_at timestamp with time zone default now(),
    last_login timestamp with time zone,
    token text,
    token_expiration timestamp with time zone,
    token_created_at timestamp with time zone,
    token_used_at timestamp with time zone,
    ip_address varchar(250),
    token_revoked boolean default false
);

-- UNIT OF MEASUREMENT
create table unit_of_measurement
(
    id           bigserial primary key,
    publicId     uuid default gen_random_uuid() unique not null,
    name         text not null,
    abbreviation text not null,
    owned_by     bigint references users (id) on delete cascade,
    is_deleted   boolean default false,
    created_at   timestamp with time zone default now(),
    updated_at   timestamp with time zone default now()
);

-- CONTAINERS
create table containers
(
    id         bigserial primary key,
    publicId   uuid default gen_random_uuid() unique not null,
    name       text not null,
    owned_by   bigint references users (id) on delete cascade,
    is_deleted boolean default false,
    created_at timestamp with time zone default now(),
    updated_at timestamp with time zone default now()
);

-- ITEMS
create table items
(
    id           bigserial primary key,
    publicId     uuid default gen_random_uuid() unique not null,
    name         text not null,
    quantity     numeric not null,
    unit_of_measurement_id bigint references unit_of_measurement (id) on delete set null,
    is_deleted   boolean default false,
    created_at   timestamp with time zone default now(),
    updated_at   timestamp with time zone default now(),
    date_in      date,
    expiration   date,
    owned_by     bigint references users (id) on delete cascade
);

-- JUNCTION TABLE
create table items_containers
(
    item_id      bigint references items (id) on delete cascade,
    container_id bigint references containers (id) on delete cascade,
    primary key (item_id, container_id)
);
