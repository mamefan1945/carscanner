package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import com.android.billingclient.api.BillingConfig;
import com.android.billingclient.api.BillingConfigResponseListener;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.d;
import com.android.billingclient.api.f;
import org.json.JSONException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class gm2 extends jj2 {
    @Override // defpackage.jj2
    public final boolean j1(int i, Parcel parcel, Parcel parcel2) {
        if (i != 1) {
            return false;
        }
        Parcelable.Creator creator = Bundle.CREATOR;
        Bundle bundle = (Bundle) np2.a(parcel);
        np2.b(parcel);
        d dVar = (d) this;
        int i2 = dVar.d;
        u13 u13Var = dVar.c;
        BillingConfigResponseListener billingConfigResponseListener = dVar.b;
        if (bundle == null) {
            he3 he3Var = he3.NULL_BUNDLE_FROM_GET_BILLING_CONFIG_SERVICE_CALL;
            BillingResult billingResult = f.h;
            int i3 = r13.zza;
            ((k23) u13Var).e(r13.b(he3Var, 13, billingResult, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
            billingConfigResponseListener.onBillingConfigResponse(billingResult, null);
        } else {
            int iA = rz2.a(bundle, "BillingClient");
            String strG = rz2.g(bundle, "BillingClient");
            BillingResult.Builder builderNewBuilder = BillingResult.newBuilder();
            builderNewBuilder.setResponseCode(iA);
            builderNewBuilder.setDebugMessage(strG);
            if (iA != 0) {
                rz2.i("BillingClient", "getBillingConfig() failed. Response code: " + iA);
                BillingResult billingResultBuild = builderNewBuilder.build();
                he3 he3Var2 = he3.BILLING_RESULT_RECEIVED_FROM_PHONESKY;
                int i4 = r13.zza;
                ((k23) u13Var).e(r13.b(he3Var2, 13, billingResultBuild, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                billingConfigResponseListener.onBillingConfigResponse(billingResultBuild, null);
            } else if (bundle.containsKey("BILLING_CONFIG")) {
                try {
                    billingConfigResponseListener.onBillingConfigResponse(builderNewBuilder.build(), new BillingConfig(bundle.getString("BILLING_CONFIG")));
                } catch (JSONException e) {
                    rz2.j("BillingClient", "Got a JSON exception trying to decode BillingConfig. \n Exception: ", e);
                    he3 he3Var3 = he3.ERROR_DECODING_BILLING_CONFIG_DATA;
                    BillingResult billingResult2 = f.h;
                    int i5 = r13.zza;
                    ((k23) u13Var).e(r13.b(he3Var3, 13, billingResult2, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                    billingConfigResponseListener.onBillingConfigResponse(billingResult2, null);
                }
            } else {
                rz2.i("BillingClient", "getBillingConfig() returned a bundle with neither an error nor a billing config response");
                builderNewBuilder.setResponseCode(6);
                BillingResult billingResultBuild2 = builderNewBuilder.build();
                he3 he3Var4 = he3.MISSING_BILLING_CONFIG_IN_GET_BILLING_CONFIG_RESPONSE;
                int i6 = r13.zza;
                ((k23) u13Var).e(r13.b(he3Var4, 13, billingResultBuild2, null, oe3.BROADCAST_ACTION_UNSPECIFIED), i2);
                billingConfigResponseListener.onBillingConfigResponse(billingResultBuild2, null);
            }
        }
        parcel2.writeNoException();
        return true;
    }
}
