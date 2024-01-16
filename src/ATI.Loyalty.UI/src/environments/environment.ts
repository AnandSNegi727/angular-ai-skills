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
  token:'eyJhbGciOiJSUzI1NiIsImtpZCI6IjhBNTBDMDM3NzI3NUI5NkExMzZBM0VCOThDOTY1OUU1IiwidHlwIjoiYXQrand0In0.eyJpc3MiOiJodHRwczovL2xveWFsdHkuZGV2MTV2Mi5kZXYubG9jYWwvaWRlbnRpdHlzZXJ2ZXIiLCJuYmYiOjE3MDUzOTI5NzcsImlhdCI6MTcwNTM5Mjk3NywiZXhwIjoxNzA1NDc5Mzc3LCJhdWQiOlsiY29uZmlndXJhdGlvbi5jb25maWd1cmF0aW9uYXBpIiwibG95YWx0eS5hcGkiLCJjb25maWd1cmF0aW9uLmNvbmZpZ3VyYXRpb25hcGkucmVhZCIsInJhYmJpdG1xIl0sInNjb3BlIjpbImNvbmZpZ3VyYXRpb24uY29uZmlndXJhdGlvbmFwaSIsImNvbmZpZ3VyYXRpb24uY29uZmlndXJhdGlvbmFwaS5yZWFkIiwibG95YWx0eS5hcGkiLCJsb3lhbHR5LmJhY2tlbmQiLCJsb3lhbHR5Lm1hbmFnZW1lbnQiLCJsb3lhbHR5Lm1hcmtldGluZyIsImxveWFsdHkucGxheWVyIiwibG95YWx0eS5wcm9wZXJ0eSIsImxveWFsdHkucmVwb3J0aW5nIiwibG95YWx0eS50cmFuc2FjdGlvbiIsInJhYmJpdG1xIiwicmFiYml0bXEuY29uZmlndXJlOiovKi8qIiwicmFiYml0bXEucmVhZDoqLyovKiIsInJhYmJpdG1xLndyaXRlOiovKi8qIl0sImNsaWVudF9pZCI6ImxveWFsdHkuYXBpLmNsaWVudCIsImp0aSI6IkVGQzU2NEMxOEIwODc0NTk0MjgyQ0JFREZGNTEyRTdBIn0.NvTKBAbLgYnokFYwA71-6ZYf5rb8Kjq0C0pjsSEiKeKZPkVWjIJXGuj2aK1x-6PpaC56lonGc77eBIkNtdzzHHzr3ICMaL8nWl1roiU1njziT3keRX1oeU_aIwDptgea9arBtRCDCHuI2_MROzObobS3G6L3PIkuKGKL1AChpFhtMsao52x2rBCQ9ECAXea18vjDRzaq_PSuGrJhzz3H5rqOvdY38TDncWXLDJhqAO6GW4eirfTi4DZwTclVYzkHE6PpS9Uuc2GdPIlHKZTwVubIZFztcpATny5CwymiTc7MQkgnAM3Gtt-2OwqVORbE9RtXNSrheVgvNUZvBjRxpA',
  web_api_url:'https://loyalty.dev15v2.dev.local/loyalty.backendapi',,
  web_api_version:'v1'
};

/*
 * For easier debugging in development mode, you can import the following file
 * to ignore zone related error stack frames such as `zone.run`, `zoneDelegate.invokeTask`.
 *
 * This import should be commented out in production mode because it will have a negative impact
 * on performance if an error is thrown.
 */
// import 'zone.js/plugins/zone-error';  // Included with Angular CLI.
