/* eslint-disable camelcase */
// This file can be replaced during build by using the `fileReplacements` array.
// `ng build` replaces `environment.ts` with `environment.prod.ts`.
// The list of file replacements can be found in `angular.json`.

// const mock = '/mock';
// const baseUrl = '/user-access-control/api/v1/';
import { UserManagerSettings, WebStorageStateStore } from 'oidc-client';
const OIDC_CLIENT_SETTINGS: UserManagerSettings = {
    authority: 'https://olty-dev16-rhel.dev.local/identityserver',
    client_id: 'loyalty.ui.client',
    redirect_uri: window.location.origin+'/ati.loyaltyui',
    post_logout_redirect_uri: window.location.origin+'/ati.loyaltyui',
    response_type: 'code',
    scope: 'openid profile admin_ui_profile loyalty.api loyalty.backend loyalty.property loyalty.management loyalty.marketing',
    filterProtocolClaims: true,
    loadUserInfo: true,
    automaticSilentRenew: true,
    includeIdTokenInSilentRenew: false,
    silent_redirect_uri: window.location.origin + '/user-access-control/assets/silent-renew.html',
    userStore: new WebStorageStateStore({ store: window.localStorage }),
    monitorSession: false,
};
export const environment = {
  production: false,
  OIDC_CLIENT_SETTINGS,
  appName: 'AT-Loyalty-UI',
  appPrefix: '_at_loyalty_ui',
  isSideNav: true,
  language: localStorage.getItem('language') || 'en-US',
  token:'',
  web_api_url:'https://olty-dev16-rhel.dev.local',
  web_api_version:'v1',
  web_propertyeapi_url:'/loyalty.propertyinfoapi/api/v1/',
  web_backendeapi_url:'/loyalty.backendapi/api/v1/',
  web_marketingapi_url:'/loyalty.marketingapi/api/v1/',
  web_managementapi_url:'/loyalty.bucketmanagementapi/api/v1/',
  propertyCode:'PS',
  web_eapi_url: window.env?.API_URL
};


/**
 * Docker environment variables,
 */
export interface IEnvironmentSettings {
  EAPI_API_URL?: string;
  API_URL?: string;
  API_URL_VERSION?: string;
  IDENTITY_SERVER_URL?: string;
  IDENTITY_SERVER_CLIENT_ID?: string;
  IDENTITY_SERVER_SCOPE?: string;
  IDENTITY_SERVER_CLIENT_SECRET?: string;
  VALID_TABS?: string[];
  VALID_TAGS?: string[];
  RABBIT_MQ_KEYS?: string[];
  IDENTITY_SERVER6_KEYS?: string[];
  ALLOWED_USER_ROLE?: string;
}

declare global {
  interface Window {
    env: IEnvironmentSettings;
  }
}

/*
 * For easier debugging in development mode, you can import the following file
 * to ignore zone related error stack frames such as `zone.run`, `zoneDelegate.invokeTask`.
 *
 * This import should be commented out in production mode because it will have a negative impact
 * on performance if an error is thrown.
 */
// import 'zone.js/plugins/zone-error';  // Included with Angular CLI.
