FROM node:24-alpine AS builder
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm install
COPY . .
RUN npm run build

FROM nginx:alpine AS runner
COPY --from=builder /app/dist /usr/share/nginx/html
COPY nginx/default.conf.template /etc/nginx/default.conf.template
EXPOSE 80
# envsubst substitutes only ${VITE_API_BASE_URL_HTTP}, leaving nginx's own $variables untouched
CMD ["/bin/sh", "-c", "envsubst '${VITE_API_BASE_URL_HTTP}' < /etc/nginx/default.conf.template > /etc/nginx/conf.d/default.conf && nginx -g 'daemon off;'"]