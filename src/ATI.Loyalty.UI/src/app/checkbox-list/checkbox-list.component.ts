import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-checkbox-list',
  templateUrl: './checkbox-list.component.html',
  styleUrls: ['./checkbox-list.component.css']
})
export class CheckboxListComponent {
  @Input() isSelectAll: boolean = true;
  @Input() isMobileView: boolean = false;
  @Input() items: { label: string, isChecked: boolean }[] = [];
  @Output() selectedItems = new EventEmitter<{ label: string, isChecked: boolean }[]>();
  checkedItems: { label: string, isChecked: boolean }[] = [];
  isMasterSelect: boolean = false;
  public ngOnInit(): void {
    this.getCheckedItemList();
  }

  checkUncheckAll() {
    for (var i = 0; i < this.items.length; i++) {
      this.items[i].isChecked = this.isMasterSelect;
    }
    this.getCheckedItemList();
  }

  isAllSelected() {
    this.isMasterSelect = this.items.every(function (item: any) {
      return item.isChecked == true;
    })
    this.getCheckedItemList();
  }

  getCheckedItemList() {
    this.checkedItems = [];
    for (var i = 0; i < this.items.length; i++) {
      if (this.items[i].isChecked)
        this.checkedItems.push(this.items[i]);
    }
    this.selectedItems.emit(this.checkedItems);
  }

}
