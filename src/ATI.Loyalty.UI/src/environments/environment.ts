/* eslint-disable camelcase */
// This file can be replaced during build by using the `fileReplacements` array.
// `ng build` replaces `environment.ts` with `environment.prod.ts`.
// The list of file replacements can be found in `angular.json`.

// const mock = '/mock';
// const baseUrl = '/user-access-control/api/v1/';
// import { UserManagerSettings, WebStorageStateStore } from 'oidc-client';
// const OIDC_CLIENT_SETTINGS: UserManagerSettings = {
//     authority: 'https://loyalty.dev15v2.dev.local/identityserver',
//     client_id: 'loyalty.api.client',
//     redirect_uri: window.location.origin,
//     post_logout_redirect_uri: window.location.origin,
//     response_type: 'code',
//     scope: 'loyalty.backend',
//     filterProtocolClaims: true,
//     loadUserInfo: true,
//     automaticSilentRenew: true,
//     includeIdTokenInSilentRenew: false,
//     silent_redirect_uri: window.location.origin + '/user-access-control/assets/silent-renew.html',
//     userStore: new WebStorageStateStore({ store: window.localStorage }),
//     monitorSession: false,
// };
export const environment = {
  production: false,
  //OIDC_CLIENT_SETTINGS,
  appName: 'AT-Loyalty-UI',
  appPrefix: '_at_loyalty_ui',
  isSideNav: true,
  language: localStorage.getItem('language') || 'en-US',
  token:'',
  web_api_url:'https://loyalty.dev15v2.dev.local',
  web_api_version:'v1',
  web_propertyeapi_url:'/loyalty.propertyinfoapi/api/v1/',
  web_backendeapi_url:'/loyalty.backendapi/api/v1/',
  web_marketingapi_url:'/loyalty.marketingapi/api/v1/',
  web_managementapi_url:'/loyalty.bucketmanagementapi/api/v1/',
  propertyCode:'PS'
};

/*
 * For easier debugging in development mode, you can import the following file
 * to ignore zone related error stack frames such as `zone.run`, `zoneDelegate.invokeTask`.
 *
 * This import should be commented out in production mode because it will have a negative impact
 * on performance if an error is thrown.
 */
// import 'zone.js/plugins/zone-error';  // Included with Angular CLI.
