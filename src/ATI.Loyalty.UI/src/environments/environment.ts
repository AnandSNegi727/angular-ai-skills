/* eslint-disable camelcase */
// This file can be replaced during build by using the `fileReplacements` array.
// `ng build` replaces `environment.ts` with `environment.prod.ts`.
// The list of file replacements can be found in `angular.json`.

// const mock = '/mock';
// const baseUrl = '/user-access-control/api/v1/';
import { UserManager, UserManagerSettings, WebStorageStateStore } from 'oidc-client';

const APP_URLS = {
  idsAuthority: 'https://olty-dev16-rhel.dev.local/identityserver',
  loyaltyUiBaseUrl: window.location.origin + '/ati.loyaltyui',
  loyaltyUiLoggedOutUrl: window.location.origin + '/ati.loyaltyui/loggedout',
  webAppBaseUrl: 'http://localhost:52000',
  webAppContinueIdsLogoutPath: '/SessionOut.aspx?continueIdsLogout=1',
  webAppSpaLogoutPath: '/SessionOut.aspx?spalogout=1',
  webAppLoginPath: '/Login.aspx',
  webAppHeartbeatPath: '/live?source=loyaltyui'
};

const OIDC_CLIENT_SETTINGS: UserManagerSettings = {
    authority: APP_URLS.idsAuthority,
    client_id: 'loyalty.ui.client',
    redirect_uri: APP_URLS.loyaltyUiBaseUrl,
    post_logout_redirect_uri: APP_URLS.loyaltyUiLoggedOutUrl,
    response_type: 'code',
    scope: 'openid profile admin_ui_profile loyalty.api loyalty.backend loyalty.property loyalty.management loyalty.marketing',
    filterProtocolClaims: true,
    loadUserInfo: true,
    automaticSilentRenew: true,
    includeIdTokenInSilentRenew: false,
    silent_redirect_uri: APP_URLS.loyaltyUiBaseUrl + '/assets/silent-renew.html',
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
  urls: APP_URLS,
  web_app_url: APP_URLS.webAppBaseUrl,
  web_app_heartbeat_path: APP_URLS.webAppHeartbeatPath,
  web_app_logout_url: APP_URLS.webAppContinueIdsLogoutPath,
  web_app_spa_logout_url: APP_URLS.webAppSpaLogoutPath,
  web_app_login_url: APP_URLS.webAppLoginPath,
  heartbeat_interval_seconds:30,
  propertyCode:'MC',
  userid:1,//Default
  isAutoConfigAllowed:false,
  loggedinusername:'oladmin',
  usergroupPermission:'',
  domainname:'dev.local'
};

/*
 * For easier debugging in development mode, you can import the following file
 * to ignore zone related error stack frames such as `zone.run`, `zoneDelegate.invokeTask`.
 *
 * This import should be commented out in production mode because it will have a negative impact
 * on performance if an error is thrown.
 */
// import 'zone.js/plugins/zone-error';  // Included with Angular CLI.
