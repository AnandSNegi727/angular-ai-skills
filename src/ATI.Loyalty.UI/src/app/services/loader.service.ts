import { Injectable, signal } from "@angular/core";

@Injectable({
  providedIn: 'root'
})
export class LoaderService {

  private count = 0;
  private loading = signal(false);

  show() {
    this.count++;
    this.loading.set(true);
  }

  hide() {
    this.count--;

    if (this.count <= 0) {
      this.count = 0;
      this.loading.set(false);
    }
  }
}
