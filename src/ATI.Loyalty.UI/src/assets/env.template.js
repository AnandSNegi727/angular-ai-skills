((window) => {
    window.env = window.env || { };
  
    // Environment variables
    window.env.API_URL = '${API_URL}';
    window.env.EAPI_API_URL = '${EAPI_API_URL}';
    window.env.IDENTITY_SERVER_URL = '${IDENTITY_SERVER_URL}';
    window.env.IDENTITY_SERVER_VERSION = '${IDENTITY_SERVER_VERSION}';
    window.env.IDENTITY_SERVER_CLIENT_ID = '${IDENTITY_SERVER_CLIENT_ID}';
    window.env.VALID_TABS = '${VALID_TABS}';
    window.env.VALID_TAGS = '${VALID_TAGS}';
    window.env.IDENTITY_SERVER6_KEYS = '${IDENTITY_SERVER6_KEYS}';
    window.env.RABBIT_MQ_KEYS = '${RABBIT_MQ_KEYS}';
    window.env.IDENTITY_SERVER_SCOPE = '${IDENTITY_SERVER_SCOPE}';
    window.env.IDENTITY_SERVER_CLIENT_SECRET = '${IDENTITY_SERVER_CLIENT_SECRET}';
    window.env.ALLOWED_USER_ROLE = '${MANAGEMENTUI_ADMIN_GROUP}';
  })(this);
  