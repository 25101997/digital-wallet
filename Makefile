dev-up-build:
	docker compose --env-file ./.env -f ./deploy/docker/docker-compose.dev.yml up --build

dev-down:
	docker compose --env-file ./.env -f ./deploy/docker/docker-compose.dev.yml down

dev-down-api:
		docker compose --env-file ./.env -f ./deploy/docker/docker-compose.dev.yml down api
		
dev-up-build-api:
	docker compose --env-file ./.env -f ./deploy/docker/docker-compose.dev.yml up --build api

dev-up-api:
	docker compose --env-file ./.env -f ./deploy/docker/docker-compose.dev.yml up api

dev-down-web:
		docker compose --env-file ./.env -f ./deploy/docker/docker-compose.dev.yml down web
		
dev-up-build-web:
	docker compose --env-file ./.env -f ./deploy/docker/docker-compose.dev.yml up --build web

dev-up-web:
	docker compose --env-file ./.env -f ./deploy/docker/docker-compose.dev.yml up web
	