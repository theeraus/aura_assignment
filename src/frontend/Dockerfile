# Use the official Node.js 20 image.
# https://hub.docker.com/_/node
FROM node:20-alpine AS base

# 1. Rebuild the source code only when needed
FROM base AS builder
WORKDIR /app
COPY src/frontend/package*.json ./
RUN npm install
COPY src/frontend/ .
RUN npm run build

# 2. Production image, copy all the files and run next
FROM base AS runner
WORKDIR /app
COPY --from=builder /app/public ./public
COPY --from=builder /app/.next ./.next
COPY --from=builder /app/node_modules ./node_modules
COPY --from=builder /app/package.json ./package.json

# Set hostname to localhost
ENV HOSTNAME "0.0.0.0"
EXPOSE 3000

CMD ["npm", "start"]
