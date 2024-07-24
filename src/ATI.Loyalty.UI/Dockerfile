
FROM nginx:1.25-alpine
RUN ls
EXPOSE 80
EXPOSE 443

WORKDIR /app

# Remove default nginx website
RUN rm -rf /usr/share/nginx/html/*

#copy nginx config
COPY /nginx.conf /etc/nginx/conf.d/default.conf

# Copy dist folder from build stage to nginx public folder
COPY ./dist/ati.loyalty.ui /usr/share/nginx/html/ati.loyaltyui

# Copy nginx config file
COPY ./src/environments/environment.ts /usr/share/nginx/html/ati.loyaltyui/assets/env.template.js

#COPY tls.crt tls.key /usr/local/share/ca-certificates/
 
# Start NgInx service
CMD envsubst < /usr/share/nginx/html/ati.loyaltyui/assets/env.template.js > /usr/share/nginx/html/ati.loyaltyui/assets/env.js && exec nginx -g 'daemon off;'
