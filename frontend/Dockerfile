# Fase 1: bouw de React-applicatie
FROM node:22-alpine AS build

WORKDIR /app

# Installeer dependencies op basis van package-lock.json
COPY package*.json ./
RUN npm ci

# Kopieer de React-broncode en maak de productieversie
COPY . .
RUN npm run build

# Fase 2: serveer de gebouwde frontend met Nginx
FROM nginx:alpine AS final

# kopieer de Nginx-configuratie en de gebouwde bestanden van de buildfase naar de runtime-image
COPY nginx.conf /etc/nginx/templates/default.conf.template
COPY --from=build /app/dist /usr/share/nginx/html

ENV API_URL=http://api:8080

EXPOSE 80
# Start Nginx in de voorgrond
CMD ["nginx", "-g", "daemon off;"]
