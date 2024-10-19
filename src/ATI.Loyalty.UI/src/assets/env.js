((window) => {
    window.env = window.env || {};
    // Environment variables
    //window.env.API_URL = 'https://managementapp.dev.wallet2-0.eapi.dev.local';
  
    //window.env.API_URL = 'https://managementapp-ui.dev.wallet2-0.eapi.dev.local';
  
    window.env.API_URL = "https://dev-corp.dev.local/configuration.managementapi";
    window.env.EAPI_API_URL =
      "https://dev-corp.dev.local/configuration.managementapi";
  
    window.env.IDENTITY_SERVER_URL = "https://dev-corp.dev.local/identityserver";
  
    window.env.IDENTITY_SERVER_SCOPE =
      "offline_access openid profile configuration.configurationapi.read configuration.configurationapi";
  
    // window.env.IDENTITY_SERVER_VERSION = 'v2';
  
    window.env.IDENTITY_SERVER_CLIENT_ID = "configuration.managementui";
  
    // window.env.IDENTITY_SERVER_SCOPE = 'oladmin';
  
    // window.env.IDENTITY_SERVER_CLIENT_SECRET = 'Password1';
    window.env.ALLOWED_USER_ROLE ="UC_Admin";
  })(this);
  