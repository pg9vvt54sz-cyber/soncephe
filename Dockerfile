# SON CEPHE – Docker ile çalıştırma: docker compose up -d  ->  http://SUNUCU_IP:8080
FROM node:20-alpine
WORKDIR /app
COPY sunucu/package.json sunucu/package-lock.json ./sunucu/
RUN cd sunucu && npm install --omit=dev --no-audit --no-fund
COPY sunucu/*.js sunucu/*.mjs sunucu/*.gz ./sunucu/
COPY sunucu/buyuk ./sunucu/buyuk
COPY web ./web
ENV PORT=8080 DATA_DIR=/app/veri
RUN mkdir -p /app/veri && chown node:node /app/veri
EXPOSE 8080
USER node
CMD ["node", "sunucu/server.js"]
