import { ILauncherCard } from '@aristocrat/components/molecules/card';
import { ISideNavConfig } from '@aristocrat/components/organisms/shell/sidenav';
import { NavigationEnd, Router } from '@angular/router';
import { IFooter } from '@aristocrat/components/organisms/shell/footer/src/footer.component';
import { SnackbarService } from '@aristocrat/components/services/snackbar';
import { ATStorageService } from '@aristocrat/components/services/storage';
import { IHeaderConfig, IHandleClickDataInterface, IHeaderChild } from '@aristocrat/components/organisms/shell/header';
import { CommonTranslateService } from 'src/common/services/common-translate.service';
import { TranslateService } from '@ngx-translate/core';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { filter, Subscription } from 'rxjs';
@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit, OnDestroy { headerConfig!: IHeaderConfig;
    footerConfig!: IFooter;
    sideNavConfig!: ISideNavConfig;
    showSideNav: boolean = true;
    private readonly subscriptions = new Subscription();
    private authEventsRegistered = false;

     constructor(
       private translate: TranslateService,
       private storage: ATStorageService,
       private common: CommonTranslateService,
       private snackbar: SnackbarService,
       private router: Router,
       private authService: AuthService
     ) {
       this.router.events
         .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
         .subscribe((event) => {
         this.updateSideNavVisibility(event.urlAfterRedirects);
         });

       this.subscriptions.add(this.common.postLoginNavigation$.subscribe((url) => {
         this.updateSideNavVisibility(url);
       }));
  }

  updateSideNavVisibility(url: string) {
    const hiddenRoutes = ['/loggedout', '/updateconfiguration'];
    this.showSideNav = !hiddenRoutes.includes(url);
  }
     ngOnInit(): void {
       this.translate.get('global').subscribe((res: any) => {
         this.headerConfig = res['headerConfig'];
         this.footerConfig = res['footerConfig'];
         this.sideNavConfig = res['sideNavConfig'];
       });
       this.registerAuthStateHandlers();
     }

     ngOnDestroy(): void {
       this.subscriptions.unsubscribe();
     }

     handleHeaderEvents(event: IHandleClickDataInterface): void {
       if (event.data?.id === 'theme') {
         this.handleChangeTheme();
       }
       if (event.data?.id === 'logout') {
         this.handleLogout();
       }
       if (event.data?.type === 'changeLanguage') {
         this.handleChangeLanguage(event.data);
         return;
       }
       if (event.type === 'link') {
         return this.handleHeaderLinks(event);
       }
     }

     handleChangeTheme() {
       const theme = window.localStorage.getItem('theme') || 'light-mode';
       const snackbarConfig = {
         type: 'success',
         message: this.common.globalTranslations.global.theme[theme],
         buttonText: 'Close',
         hideAfter: 5000,
       };
       this.snackbar.openSnackBar(snackbarConfig);
     }

     handleChangeLanguage(data: IHeaderChild) {
       this.storage.ls.setItem('language', data.value!, false);
       window.location.reload();
     }

     handleLogout() {
       this.authService.notifyOtherTabs();
       this.authService.signout();
     }

     handleHeaderLinks(_event: IHandleClickDataInterface) {
       if (_event.data.redirectPage) {
         window.location = _event.data.url;
       }
     }
       
     handleSidenavEvents(event: IHandleClickDataInterface): void {
    if (event.type === 'link') {
      this.sideNavConfig?.menu.forEach((item: any) => {
        item.selected = item.id === event.data.id;
      });
      this.handleSidenavLinks(event.data.url);
    }
  }

  navigateRouter(url: string): void {
    this.router.navigateByUrl(url);
  }

  handleSidenavLinks(url: string): void {
    this.navigateRouter(url);
  }
  title = 'ATI.Loyalty.UI';
  apiUrl: string = 'Comp'

  private registerAuthStateHandlers() {
    this.subscriptions.add(this.authService.logoutFromOtherApp.subscribe(() => {
      this.handleLogoutviaids(true);
    }));

    if (this.authEventsRegistered || !this.authService.manager?.events) {
      return;
    }

    this.authEventsRegistered = true;
    this.authService.manager.events.addUserSignedOut(() => this.handleLogoutviaids(true));
    this.authService.manager.events.addAccessTokenExpired(() => this.handleLogoutviaids(true));
    this.authService.manager.events.addSilentRenewError(() => this.handleLogoutviaids(true));
  }

  handleLogoutviaids(otherTab = false) {
    if (!otherTab) {
      this.handleLogout();
      return;
    }

    this.clearAuthState().finally(() => {
      this.router.navigateByUrl('/loggedout');
    });
  }

  private async clearAuthState() {
    try {
      await this.authService.manager?.removeUser();
    } catch (error) { }

    this.authService.clearSessionTimeout();
    this.authService.setUserDetails(null);
    this.storage.ls.deleteItem('isLoggedIn', true);
    sessionStorage.removeItem('returnUrl');
  }

}
