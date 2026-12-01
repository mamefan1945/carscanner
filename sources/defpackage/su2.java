package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import com.android.billingclient.api.AlternativeBillingOnlyAvailabilityListener;
import com.android.billingclient.api.AlternativeBillingOnlyReportingDetails;
import com.android.billingclient.api.AlternativeBillingOnlyReportingDetailsListener;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.ExternalOfferAvailabilityListener;
import com.android.billingclient.api.ExternalOfferReportingDetails;
import com.android.billingclient.api.ExternalOfferReportingDetailsListener;
import com.android.billingclient.api.f;
import org.json.JSONException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class su2 extends jj2 {
    public final /* synthetic */ byte b = 2;
    public final u13 c;
    public final int d;
    public final Object e;

    public su2(AlternativeBillingOnlyAvailabilityListener alternativeBillingOnlyAvailabilityListener, k23 k23Var, int i) {
        super("com.android.vending.billing.IInAppBillingIsAlternativeBillingOnlyAvailableCallback", (byte) 1);
        this.e = alternativeBillingOnlyAvailabilityListener;
        this.c = k23Var;
        this.d = i;
    }

    @Override // defpackage.jj2
    public final boolean j1(int i, Parcel parcel, Parcel parcel2) {
        byte b = this.b;
        u13 u13Var = this.c;
        int i2 = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                if (i != 1) {
                    return false;
                }
                Parcelable.Creator creator = Bundle.CREATOR;
                Bundle bundle = (Bundle) np2.a(parcel);
                np2.b(parcel);
                AlternativeBillingOnlyReportingDetailsListener alternativeBillingOnlyReportingDetailsListener = (AlternativeBillingOnlyReportingDetailsListener) obj;
                if (bundle == null) {
                    he3 he3Var = he3.NULL_BUNDLE_FROM_CREATE_ALTERNATIVE_BILLING_ONLY_TOKEN_SERVICE_CALL;
                    BillingResult billingResult = f.h;
                    int i3 = r13.zza;
                    ((k23) u13Var).e(r13.b(he3Var, 15, billingResult, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                    alternativeBillingOnlyReportingDetailsListener.onAlternativeBillingOnlyTokenResponse(billingResult, null);
                } else {
                    int iA = rz2.a(bundle, "BillingClient");
                    BillingResult billingResultA = f.a(iA, rz2.g(bundle, "BillingClient"));
                    if (iA != 0) {
                        rz2.i("BillingClient", "createAlternativeBillingOnlyReportingDetailsAsync() failed. Response code: " + iA);
                        he3 he3Var2 = he3.BILLING_RESULT_RECEIVED_FROM_PHONESKY;
                        int i4 = r13.zza;
                        ((k23) u13Var).e(r13.b(he3Var2, 15, billingResultA, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                        alternativeBillingOnlyReportingDetailsListener.onAlternativeBillingOnlyTokenResponse(billingResultA, null);
                    } else {
                        try {
                            alternativeBillingOnlyReportingDetailsListener.onAlternativeBillingOnlyTokenResponse(billingResultA, new AlternativeBillingOnlyReportingDetails(bundle.getString("CREATE_ALTERNATIVE_BILLING_ONLY_REPORTING_DETAILS")));
                        } catch (JSONException e) {
                            rz2.j("BillingClient", "Error when parsing invalid alternative billing only reporting details. \n Exception: ", e);
                            he3 he3Var3 = he3.ERROR_DECODING_ALTERNATIVE_BILLING_ONLY_REPORTING_DETAILS;
                            BillingResult billingResult2 = f.h;
                            int i5 = r13.zza;
                            ((k23) u13Var).e(r13.b(he3Var3, 15, billingResult2, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                            alternativeBillingOnlyReportingDetailsListener.onAlternativeBillingOnlyTokenResponse(billingResult2, null);
                        }
                    }
                }
                return true;
            case 1:
                if (i != 1) {
                    return false;
                }
                Parcelable.Creator creator2 = Bundle.CREATOR;
                Bundle bundle2 = (Bundle) np2.a(parcel);
                np2.b(parcel);
                ExternalOfferReportingDetailsListener externalOfferReportingDetailsListener = (ExternalOfferReportingDetailsListener) obj;
                if (bundle2 == null) {
                    he3 he3Var4 = he3.NULL_BUNDLE_FROM_CREATE_EXTERNAL_PAYMENT_REPORTING_DETAILS_SERVICE_CALL;
                    BillingResult billingResult3 = f.h;
                    int i6 = r13.zza;
                    ((k23) u13Var).e(r13.b(he3Var4, 24, billingResult3, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                    externalOfferReportingDetailsListener.onExternalOfferReportingDetailsResponse(billingResult3, null);
                } else {
                    int iA2 = rz2.a(bundle2, "BillingClient");
                    BillingResult billingResultA2 = f.a(iA2, rz2.g(bundle2, "BillingClient"));
                    if (iA2 != 0) {
                        rz2.i("BillingClient", "createExternalOfferReportingDetailsAsync() failed. Response code: " + iA2);
                        he3 he3Var5 = he3.BILLING_RESULT_RECEIVED_FROM_PHONESKY;
                        int i7 = r13.zza;
                        ((k23) u13Var).e(r13.b(he3Var5, 24, billingResultA2, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                        externalOfferReportingDetailsListener.onExternalOfferReportingDetailsResponse(billingResultA2, null);
                    } else {
                        try {
                            externalOfferReportingDetailsListener.onExternalOfferReportingDetailsResponse(billingResultA2, new ExternalOfferReportingDetails(bundle2.getString("CREATE_EXTERNAL_PAYMENT_REPORTING_DETAILS")));
                        } catch (JSONException e2) {
                            rz2.j("BillingClient", "Error when parsing invalid external offer reporting details. \n Exception: ", e2);
                            he3 he3Var6 = he3.ERROR_DECODING_EXTERNAL_OFFER_REPORTING_DETAILS;
                            BillingResult billingResult4 = f.h;
                            int i8 = r13.zza;
                            ((k23) u13Var).e(r13.b(he3Var6, 24, billingResult4, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                            externalOfferReportingDetailsListener.onExternalOfferReportingDetailsResponse(billingResult4, null);
                        }
                    }
                }
                return true;
            case 2:
                if (i != 1) {
                    return false;
                }
                Parcelable.Creator creator3 = Bundle.CREATOR;
                Bundle bundle3 = (Bundle) np2.a(parcel);
                np2.b(parcel);
                AlternativeBillingOnlyAvailabilityListener alternativeBillingOnlyAvailabilityListener = (AlternativeBillingOnlyAvailabilityListener) obj;
                if (bundle3 == null) {
                    he3 he3Var7 = he3.NULL_BUNDLE_FROM_IS_ALTERNATIVE_BILLING_ONLY_AVAILABLE_SERVICE_CALL;
                    BillingResult billingResult5 = f.h;
                    int i9 = r13.zza;
                    ((k23) u13Var).e(r13.b(he3Var7, 14, billingResult5, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                    alternativeBillingOnlyAvailabilityListener.onAlternativeBillingOnlyAvailabilityResponse(billingResult5);
                } else {
                    int iA3 = rz2.a(bundle3, "BillingClient");
                    BillingResult billingResultA3 = f.a(iA3, rz2.g(bundle3, "BillingClient"));
                    if (iA3 != 0) {
                        rz2.i("BillingClient", "isAlternativeBillingOnlyAvailableAsync() failed. Response code: " + iA3);
                        he3 he3Var8 = he3.BILLING_RESULT_RECEIVED_FROM_PHONESKY;
                        int i10 = r13.zza;
                        ((k23) u13Var).e(r13.b(he3Var8, 14, billingResultA3, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                    }
                    alternativeBillingOnlyAvailabilityListener.onAlternativeBillingOnlyAvailabilityResponse(billingResultA3);
                }
                return true;
            default:
                if (i != 1) {
                    return false;
                }
                Parcelable.Creator creator4 = Bundle.CREATOR;
                Bundle bundle4 = (Bundle) np2.a(parcel);
                np2.b(parcel);
                ExternalOfferAvailabilityListener externalOfferAvailabilityListener = (ExternalOfferAvailabilityListener) obj;
                if (bundle4 == null) {
                    he3 he3Var9 = he3.NULL_BUNDLE_FROM_IS_EXTERNAL_PAYMENT_AVAILABLE_SERVICE_CALL;
                    BillingResult billingResult6 = f.h;
                    int i11 = r13.zza;
                    ((k23) u13Var).e(r13.b(he3Var9, 23, billingResult6, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                    externalOfferAvailabilityListener.onExternalOfferAvailabilityResponse(billingResult6);
                } else {
                    int iA4 = rz2.a(bundle4, "BillingClient");
                    BillingResult billingResultA4 = f.a(iA4, rz2.g(bundle4, "BillingClient"));
                    if (iA4 != 0) {
                        rz2.i("BillingClient", "isExternalOfferAvailableAsync() failed. Response code: " + iA4);
                        he3 he3Var10 = he3.BILLING_RESULT_RECEIVED_FROM_PHONESKY;
                        int i12 = r13.zza;
                        ((k23) u13Var).e(r13.b(he3Var10, 23, billingResultA4, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                    }
                    externalOfferAvailabilityListener.onExternalOfferAvailabilityResponse(billingResultA4);
                }
                return true;
        }
    }

    public su2(AlternativeBillingOnlyReportingDetailsListener alternativeBillingOnlyReportingDetailsListener, k23 k23Var, int i) {
        super("com.android.vending.billing.IInAppBillingCreateAlternativeBillingOnlyTokenCallback", (byte) 1);
        this.e = alternativeBillingOnlyReportingDetailsListener;
        this.c = k23Var;
        this.d = i;
    }

    public su2(ExternalOfferAvailabilityListener externalOfferAvailabilityListener, k23 k23Var, int i) {
        super("com.android.vending.billing.IInAppBillingIsExternalPaymentAvailableCallback", (byte) 1);
        this.e = externalOfferAvailabilityListener;
        this.c = k23Var;
        this.d = i;
    }

    public su2(ExternalOfferReportingDetailsListener externalOfferReportingDetailsListener, k23 k23Var, int i) {
        super("com.android.vending.billing.IInAppBillingCreateExternalPaymentReportingDetailsCallback", (byte) 1);
        this.e = externalOfferReportingDetailsListener;
        this.c = k23Var;
        this.d = i;
    }
}
