import { environment } from "src/environments/environment";

export class RewardRuleHelper {
    permissionList: any = environment.usergroupPermission;
    constructor() {
    }
    isPermissionExist(permissionName: string): boolean {
        let permissionExist: boolean = false;
        let permission = this.permissionList.find((x: any) => x.FunctionName === permissionName)
        if (permission != undefined)
            permissionExist = true;
        return permissionExist;
    }
}
