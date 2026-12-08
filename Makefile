COMPOSE_FILE = docker-compose.yml
DATA_DIR = $(HOME)/data

all: build up

$(DATA_DIR)/postgre:
	mkdir -p $(DATA_DIR)/postgre

$(DATA_DIR)/minio:
	mkdir -p $(DATA_DIR)/minio

$(DATA_DIR)/frontend:
	mkdir -p $(DATA_DIR)/frontend


build: $(DATA_DIR)/postgre $(DATA_DIR)/minio $(DATA_DIR)/frontend
	docker compose -f $(COMPOSE_FILE) build

up: $(DATA_DIR)/postgre $(DATA_DIR)/minio $(DATA_DIR)/frontend
	docker compose -f $(COMPOSE_FILE) up -d

down:
	docker compose -f $(COMPOSE_FILE) down

start:
	docker compose -f $(COMPOSE_FILE) start

stop:
	docker compose -f $(COMPOSE_FILE) stop

logs:
	docker compose -f $(COMPOSE_FILE) logs -f

ps:
	docker compose -f $(COMPOSE_FILE) ps

clean:
	docker compose -f $(COMPOSE_FILE) down --rmi all

fclean:
	docker compose -f $(COMPOSE_FILE) down --rmi all --volumes
	sudo rm -rf $(DATA_DIR)

re: fclean all

.PHONY: all build up down clean fclean re start stop logs ps