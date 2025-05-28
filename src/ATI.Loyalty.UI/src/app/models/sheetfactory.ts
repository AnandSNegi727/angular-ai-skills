import { Configuiconstant } from "../shared/constants/Configuiconstant";
import { Countdownsheet } from "../configurationsheet/countdownsheet";
import { Sheet } from "../abstraction/sheet";
import { Funcauthorization } from "../configurationsheet/funcauthorization";
import { Funcauthorizationreason } from "../configurationsheet/funcauthorizationreason";
import { Printer } from "../configurationsheet/printer";
import { Outlettypesheet } from "../configurationsheet/outlettypesheet";
import { Outletsheet } from "../configurationsheet/outletsheet";
import { Configsheet } from "../configurationsheet/configsheet";
import { Configdetailsheet } from "../configurationsheet/configdetailsheet";
import { Configpropdetailsheet } from "../configurationsheet/configpropdetailsheet";
import { Propertysheet } from "../configurationsheet/propertysheet";
import { Paymentmethod } from "../configurationsheet/paymentmethod";
import { Outletpaymentmethod } from "../configurationsheet/outletpaymentmethod";
import { RevenueCenter } from "../configurationsheet/revenue-center";
import { RevenueCenterGroup } from "../configurationsheet/revenue-center-group";
import { Compitemsheet } from "../configurationsheet/compitemsheet";
import { EnrollmentDefault } from "../configurationsheet/enrollment-default";
import { AdjustmentLimitByBucketType } from "../configurationsheet/adjustment-limit-by-bucket-type";
import { Playertransactionlimits } from "../configurationsheet/playertransactionlimits";
import { ConfigureIdentification } from "../configurationsheet/configureIdentification";
import { ConfigureDuplicateCriteria } from "../configurationsheet/configure-duplicate-criteria";
import { Comprevenuegroupmapping } from "../configurationsheet/comprevenuegroupmapping";
import { Dcompmatrix } from "../configurationsheet/dcompmatrix";
import { DcompConfiguration } from "../configurationsheet/dcomp-configuration";
import { Offersubtype } from "../configurationsheet/offersubtype";
import { Offertype } from "../configurationsheet/offertype";
import { ConfigureEnrolmentType } from "../configurationsheet/configure-enrollment-type";
import { Configuretiersheet } from "../configurationsheet/configuretiersheet";
import { Configuretierbonussheet } from "../configurationsheet/configuretierbonussheet";
import { EnrollmentOther } from "../configurationsheet/enrollment-other";
import { AdtRangeGroup } from "../configurationsheet/adtrangegroup";
import { AdtRangeName } from "../configurationsheet/adtrangename";
import { Programtype } from "../configurationsheet/programtype";
import { Programsubtype } from "../configurationsheet/programsubtype";
import { DCompBucketConfiguration } from "../configurationsheet/dCompBucketConfiguration";
import { GameTypeSheet } from "../configurationsheet/gametypesheet";
import { PropertyGroups } from "../configurationsheet/propertyGroups"
import { TripType } from "../configurationsheet/triptype";
import { Rewardrule } from "../configurationsheet/rewardrule";
import { TripStart } from "../configurationsheet/tripstart";
import { ManageTripDefinition } from "../configurationsheet/manage-trip-definition";
import { TripPropertyGroups } from "../configurationsheet/tripPropertyGroups";
import { TripCriteria } from "../configurationsheet/tripcriteria";
import { BucketExpirationRule } from "../configurationsheet/bucket-expiration-rule";
import { PromoExpirationRule } from "../configurationsheet/promoexpirationrule";
import { CompslipComponent } from "../components/compslip/compslip.component";
import { CompSlip } from "../configurationsheet/comp-slip";
import { RewardRuleCollection } from "../components/rewardRuleList/rewardRuleCollection";


export class Sheetfactory {
  CresteSheetInstance(sheetname: string): Sheet {
    if (sheetname === Configuiconstant.COUNTDOWNSHEETNAME) {
      return new Countdownsheet();
    }
    if (sheetname === Configuiconstant.COMPITEMSHEETNAME) {
      return new Compitemsheet();
    }
    else if (sheetname === Configuiconstant.FUNCAUTH) {
      return new Funcauthorization();
    }
    else if (sheetname === Configuiconstant.FUNCAUTHREASON) {
      return new Funcauthorizationreason();
    }
    else if (sheetname === Configuiconstant.PRINTER) {
      return new Printer();
    }
    else if (sheetname === Configuiconstant.OUTLETTYPE) {
      return new Outlettypesheet();
    }
    else if (sheetname === Configuiconstant.OUTLET) {
      return new Outletsheet();
    }
    else if (sheetname === Configuiconstant.CONFIG) {
      return new Configsheet();
    }
    else if (sheetname === Configuiconstant.CONFIGDETAIL) {
      return new Configdetailsheet();
    }
    else if (sheetname === Configuiconstant.CONFIGPROPDETAIL) {
      return new Configpropdetailsheet();
    }
    else if (sheetname === Configuiconstant.PROPERTY) {
      return new Propertysheet();
    }
    else if (sheetname === Configuiconstant.PROPERTYGROUPS) {
      return new PropertyGroups();
    }
    else if (sheetname === Configuiconstant.PAYMENTMETHODSHEETNAME) {
      return new Paymentmethod();
    }
    else if (sheetname === Configuiconstant.OUTLETPAYMENTMETHODSHEETNAME) {
      return new Outletpaymentmethod();
    }
    else if (sheetname === Configuiconstant.REVENUECENTERSHEETNAME) {
      return new RevenueCenter();
    }
    else if (sheetname === Configuiconstant.REVENUECENTERGROUPSHEETNAME) {
      return new RevenueCenterGroup();
    }
    else if (sheetname === Configuiconstant.ENROLLMENTDEFAULT) {
      return new EnrollmentDefault();
    }
    else if (sheetname === Configuiconstant.ADJUSTMENTLIMITBYBUCKETTYPE) {
      return new AdjustmentLimitByBucketType();
    }
    else if (sheetname === Configuiconstant.PLAYERTRANSACTIONLIMITS) {
      return new Playertransactionlimits();
    }
    else if (sheetname === Configuiconstant.CONFIGUREIDENTIFICATION) {
      return new ConfigureIdentification();
    }
    else if (sheetname === Configuiconstant.CONFIGUREDUPLICATECRITERIA) {
      return new ConfigureDuplicateCriteria();
    }
    else if (sheetname === Configuiconstant.COMPREVENUEGROUPMAPPING) {
      return new Comprevenuegroupmapping();
    }
    else if (sheetname === Configuiconstant.DCOMPMATRIX) {
      return new Dcompmatrix();
    }
    else if (sheetname === Configuiconstant.DCompConfiguration) {
      return new DcompConfiguration();
    }
    else if (sheetname === Configuiconstant.OFFERTYPESHEETNAME) {
      return new Offertype();
    }
    else if (sheetname === Configuiconstant.CONFIGUREENROLLMENTTYPE) {
      return new ConfigureEnrolmentType();
    }
    else if (sheetname === Configuiconstant.OFFERSUBTYPESHEETNAME) {
      return new Offersubtype();
    }
    else if (sheetname === Configuiconstant.CONFIGURETIER) {
      return new Configuretiersheet();
    }
    else if (sheetname === Configuiconstant.CONFIGURETIERBONUS) {
      return new Configuretierbonussheet();
    }
    else if (sheetname === Configuiconstant.DCOMPBUCKETCONFIGURATION) {
      return new DCompBucketConfiguration();
    }
    else if (sheetname === Configuiconstant.ADTRANGEGROUPSHEETNAME) {
      return new AdtRangeGroup();
    }
    else if (sheetname === Configuiconstant.ADTRANGENAMESHEETNAME) {
      return new AdtRangeName();
    }
    else if (sheetname === Configuiconstant.CONFIGUREENROLLMENTOTHER) {
      return new EnrollmentOther();
    }
    else if(sheetname === Configuiconstant.PROGRAMTYPESHEETNAME)
    {
        return new Programtype();
    }
    else if(sheetname === Configuiconstant.PROGRAMSUBTYPESHEETNAME)
    {
        return new Programsubtype();
    }
    else if (sheetname === Configuiconstant.TRIPTYPESHEETNAME) {
      return new TripType();
    }
    else if (sheetname === Configuiconstant.TRIPSTARTSHEETNAME) {
      return new TripStart();
    }
    else if (sheetname === Configuiconstant.PROMOEXPIRATIONRULESHEETNAME) {
      return new PromoExpirationRule();
    }
    else if (sheetname === Configuiconstant.TRIPPROPERTYGROUPSHEETNAME) {
      return new TripPropertyGroups();
    }
    else if (sheetname === Configuiconstant.TRIPCRITERIASHEETNAME) {
      return new TripCriteria();
    }
    else if (sheetname === Configuiconstant.GAMETYPESHEETNAME) {
      return new GameTypeSheet();
    }
    else if (sheetname === Configuiconstant.REWARDRULE) {
      return new Rewardrule();
    }
    else if (sheetname === Configuiconstant.TRIP) {
      return new ManageTripDefinition();
    }
    else if (sheetname === Configuiconstant.BUCKETEXPIRATIONRULE) {
      return new BucketExpirationRule();
    }
    else if (sheetname === 'Comp Slip') {
      return new CompSlip();
    }
     else if (sheetname === Configuiconstant.RewardRuleCollection) {
      return new RewardRuleCollection();
    }
    else {
      throw new Error('Invalid sheet type');
    }
  }
}
